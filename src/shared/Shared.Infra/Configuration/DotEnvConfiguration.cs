using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Primitives;
namespace Shared.Infra.Configuration;

public static class DotEnvConfiguration
{
    public static readonly IReadOnlyList<string> Environments = ["Development", "QA", "UAT", "Production"];

    public static IConfigurationBuilder AddDotEnvFiles(this IConfigurationBuilder config, string contentRoot, string environmentName)
    {
        if (!Environments.Contains(environmentName, StringComparer.OrdinalIgnoreCase))
            throw new InvalidOperationException($"Unknown environment '{environmentName}'. Use {string.Join(", ", Environments)}.");

        var fileName = $".env.{environmentName.ToLowerInvariant()}";
        var searched = Directories(contentRoot).ToList();
        var dir = searched.FirstOrDefault(d => File.Exists(Path.Combine(d, fileName)))
                  ?? throw new InvalidOperationException(
                      $"{fileName} was not found (looked in {string.Join(", ", searched)}). The {environmentName} environment takes its settings " +
                      "from it; copy .env.example to the solution folder (or next to the published app) and fill it in.");

        foreach (var json in config.Sources.OfType<JsonConfigurationSource>().Where(s => s.Path is not null
                     && !string.Equals(s.Path, "appsettings.json", StringComparison.OrdinalIgnoreCase)
                     && s.Path.StartsWith("appsettings.", StringComparison.OrdinalIgnoreCase)).ToList())
            config.Sources.Remove(json);

        config.Sources.Add(new DotEnvConfigurationSource(dir, fileName));
        return config;
    }

    private static IEnumerable<string> Directories(string contentRoot)
    {
        var dirs = new List<string> { contentRoot, AppContext.BaseDirectory };
        var parents = new List<string>();
        for (var d = new DirectoryInfo(contentRoot).Parent; d is not null && parents.Count < 4; d = d.Parent)
        {
            parents.Add(d.FullName);
            if (d.GetFiles("*.sln").Length > 0) { dirs.AddRange(parents); break; }
        }
        return dirs.Select(d => Path.GetFullPath(d).TrimEnd(Path.DirectorySeparatorChar)).Distinct(StringComparer.Ordinal);
    }

    public static IReadOnlyDictionary<string, string> ReadFile(string path) =>
        Parse(File.ReadAllLines(path)).GroupBy(x => x.Key.Replace("__", ":"), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Last().Value, StringComparer.OrdinalIgnoreCase);

    internal static IEnumerable<(string Key, string Value)> Parse(IEnumerable<string> lines)
    {
        foreach (var raw in lines)
        {
            var line = raw.Trim();
            if (line.Length == 0 || line[0] == '#') continue;
            if (line.StartsWith("export ", StringComparison.Ordinal)) line = line[7..].TrimStart();
            var eq = line.IndexOf('=');
            if (eq <= 0) continue;
            var key = line[..eq].Trim();
            var value = line[(eq + 1)..].Trim();

            if (value.Length >= 2 && value[0] == '"' && value.LastIndexOf('"') > 0)
            {
                value = value[1..value.LastIndexOf('"')];
                var sb = new StringBuilder(value.Length);
                for (var i = 0; i < value.Length; i++)
                {
                    if (value[i] == '\\' && i + 1 < value.Length)
                    {
                        var c = value[++i];
                        sb.Append(c switch { 'n' => '\n', 't' => '\t', 'r' => '\r', _ => c });
                    }
                    else sb.Append(value[i]);
                }
                value = sb.ToString();
            }
            else if (value.Length >= 2 && value[0] == '\'' && value.LastIndexOf('\'') > 0)
                value = value[1..value.LastIndexOf('\'')];
            else
            {
                var hash = value.IndexOf(" #", StringComparison.Ordinal);
                if (hash >= 0) value = value[..hash].TrimEnd();
            }
            yield return (key, value);
        }
    }

    internal sealed class DotEnvConfigurationSource(string directory, string fileName) : IConfigurationSource
    {
        public IConfigurationProvider Build(IConfigurationBuilder builder) => new DotEnvConfigurationProvider(directory, fileName);
    }

    internal sealed class DotEnvConfigurationProvider : ConfigurationProvider, IDisposable
    {
        private readonly string path;
        private readonly PhysicalFileProvider files;
        private readonly IDisposable watch;
        private readonly object gate = new();
        private Timer? debounce;

        public DotEnvConfigurationProvider(string directory, string fileName)
        {
            path = Path.Combine(directory, fileName);
            files = new PhysicalFileProvider(directory);
            watch = ChangeToken.OnChange(() => files.Watch(fileName), Changed);
        }

        public override void Load()
        {
            Data = Read();
            Console.WriteLine($"Configuration: loaded {path} ({Data.Count} settings).");
        }

        private Dictionary<string, string?> Read()
        {
            var values = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
            foreach (var (key, value) in Parse(File.ReadAllLines(path)))
            {
                var name = key.Replace("__", ":");
                values[name] = value;
                foreach (var prefix in new[] { "ASPNETCORE_", "DOTNET_" })
                    if (key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) && key.Length > prefix.Length)
                        values[name[prefix.Length..]] = value;
            }
            return values;
        }

        private void Changed()
        {
            lock (gate)
            {
                debounce?.Dispose();
                debounce = new Timer(_ => Reload(), null, TimeSpan.FromMilliseconds(500), Timeout.InfiniteTimeSpan);
            }
        }

        private void Reload()
        {
            for (var attempt = 1; ; attempt++)
            {
                try
                {
                    if (!File.Exists(path)) { Console.WriteLine($"Configuration: {path} was removed; keeping the last values."); return; }
                    Data = Read();
                    Console.WriteLine($"Configuration: {path} changed; reloaded {Data.Count} settings.");
                    OnReload();
                    return;
                }
                catch (IOException) when (attempt < 5) { Thread.Sleep(200 * attempt); }
                catch (Exception e) { Console.WriteLine($"Configuration: could not reload {path} ({e.Message}); keeping the last values."); return; }
            }
        }

        public void Dispose()
        {
            watch.Dispose();
            debounce?.Dispose();
            files.Dispose();
        }
    }
}
