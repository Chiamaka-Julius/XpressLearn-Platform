namespace XpressLearn.Web.Models;

public sealed class LeaderboardEntry
{
    public string CategoryName { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public decimal TotalScore { get; set; }
    public int CourseCount { get; set; }
    public int AttemptCount { get; set; }
}
