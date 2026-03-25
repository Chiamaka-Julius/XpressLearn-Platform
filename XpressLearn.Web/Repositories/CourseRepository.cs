using System.Data;
using Dapper;
using XpressLearn.Web.Infrastructure.Data;
using XpressLearn.Web.Models;
using XpressLearn.Web.ViewModels;

namespace XpressLearn.Web.Repositories;

public sealed class CourseRepository(IDbConnectionFactory connectionFactory) : ICourseRepository
{
    public async Task<IReadOnlyList<CourseListItem>> GetCoursesAsync(CancellationToken cancellationToken = default)
    {
        using var connection = connectionFactory.CreateConnection();
        var command = new CommandDefinition(
            StoredProcedures.GetCourses,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        var courses = await connection.QueryAsync<CourseListItem>(command);
        return courses.ToList();
    }

    public async Task<IReadOnlyList<InstructorOption>> GetInstructorsAsync(CancellationToken cancellationToken = default)
    {
        using var connection = connectionFactory.CreateConnection();
        var command = new CommandDefinition(
            StoredProcedures.GetInstructors,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        var instructors = await connection.QueryAsync<InstructorOption>(command);
        return instructors.ToList();
    }

    public async Task<IReadOnlyList<string>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        using var connection = connectionFactory.CreateConnection();
        var command = new CommandDefinition(
            StoredProcedures.GetCourseCategories,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        var categories = await connection.QueryAsync<string>(command);
        return categories.ToList();
    }

    public async Task<CreateCourseViewModel?> GetCourseForEditAsync(int courseId, CancellationToken cancellationToken = default)
    {
        using var connection = connectionFactory.CreateConnection();
        var command = new CommandDefinition(
            StoredProcedures.GetCourseById,
            new { CourseId = courseId },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<CreateCourseViewModel>(command);
    }

    public async Task<int> CreateCourseAsync(CreateCourseViewModel model, string? storedFilePath, CancellationToken cancellationToken = default)
    {
        using var connection = connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@Title", model.Title);
        parameters.Add("@Description", model.Description);
        parameters.Add("@CategoryName", model.CategoryName);
        parameters.Add("@InstructorId", model.InstructorId);
        parameters.Add("@DifficultyLevel", model.DifficultyLevel);
        parameters.Add("@DurationInMinutes", model.DurationInMinutes);
        parameters.Add("@ThumbnailPath", storedFilePath);
        parameters.Add("@ResourceFilePath", storedFilePath);

        var command = new CommandDefinition(
            StoredProcedures.CreateCourse,
            parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        return await connection.ExecuteScalarAsync<int>(command);
    }

    public async Task UpdateCourseAsync(CreateCourseViewModel model, string? storedFilePath, CancellationToken cancellationToken = default)
    {
        using var connection = connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@CourseId", model.CourseId);
        parameters.Add("@Title", model.Title);
        parameters.Add("@Description", model.Description);
        parameters.Add("@CategoryName", model.CategoryName);
        parameters.Add("@InstructorId", model.InstructorId);
        parameters.Add("@DifficultyLevel", model.DifficultyLevel);
        parameters.Add("@DurationInMinutes", model.DurationInMinutes);
        parameters.Add("@ThumbnailPath", storedFilePath);
        parameters.Add("@ResourceFilePath", storedFilePath);

        var command = new CommandDefinition(
            StoredProcedures.UpdateCourse,
            parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        await connection.ExecuteAsync(command);
    }

    public async Task DeleteCourseAsync(int courseId, CancellationToken cancellationToken = default)
    {
        using var connection = connectionFactory.CreateConnection();
        var command = new CommandDefinition(
            StoredProcedures.DeleteCourse,
            new { CourseId = courseId },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        await connection.ExecuteAsync(command);
    }
}
