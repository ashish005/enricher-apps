namespace Shared.App;

public class RequestResponse
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = null!;
    public dynamic Data { get; set; } = null!;
    public IEnumerable<dynamic> Entities { get; set; } = [];
}
