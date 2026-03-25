using XpressLearn.Web.Models;
using XpressLearn.Web.ViewModels;

namespace XpressLearn.Web.Repositories;

public interface ICourseRepository
{
    Task<IReadOnlyList<CourseListItem>> GetCoursesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<InstructorOption>> GetInstructorsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> GetCategoriesAsync(CancellationToken cancellationToken = default);
    Task<CreateCourseViewModel?> GetCourseForEditAsync(int courseId, CancellationToken cancellationToken = default);
    Task<int> CreateCourseAsync(CreateCourseViewModel model, string? storedFilePath, CancellationToken cancellationToken = default);
    Task UpdateCourseAsync(CreateCourseViewModel model, string? storedFilePath, CancellationToken cancellationToken = default);
    Task DeleteCourseAsync(int courseId, CancellationToken cancellationToken = default);
}
