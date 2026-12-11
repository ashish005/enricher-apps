using System.Threading;
using System.Threading.Tasks;

namespace Rms.BAL.Services;

public interface ICourseService
{
    Task<CourseDto> GetCourseAsync(Guid courseId, CancellationToken ct = default);
}

public sealed record CourseDto(Guid CourseId, string Code, string Name);
