namespace XpressLearn.Web.Models;

public sealed class HomeDashboardViewModel
{
    public IReadOnlyList<CourseListItem> RecentCourses { get; init; } = [];
    public IReadOnlyList<LeaderboardEntry> TopCategoryLeaders { get; init; } = [];
}
