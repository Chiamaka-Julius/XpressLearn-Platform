namespace XpressLearn.Web.Models;

public sealed class CourseListItem
{
    public int CourseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string InstructorName { get; set; } = string.Empty;
    public string DifficultyLevel { get; set; } = string.Empty;
    public string? ThumbnailPath { get; set; }
    public string? ResourceFilePath { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
