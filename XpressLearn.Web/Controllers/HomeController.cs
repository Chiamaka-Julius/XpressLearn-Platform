using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using XpressLearn.Web.Models;
using XpressLearn.Web.Repositories;

namespace XpressLearn.Web.Controllers;

public sealed class HomeController(ICourseRepository courseRepository, ILeaderboardRepository leaderboardRepository) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var courses = await courseRepository.GetCoursesAsync(cancellationToken);
        var leaderboard = await leaderboardRepository.GetCategoryLeaderboardAsync(cancellationToken);

        var model = new HomeDashboardViewModel
        {
            RecentCourses = courses
                .OrderByDescending(course => course.CreatedAtUtc)
                .Take(6)
                .ToList(),
            TopCategoryLeaders = leaderboard.Take(6).ToList()
        };

        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
