using Microsoft.AspNetCore.Mvc;
using XpressLearn.Web.Repositories;

namespace XpressLearn.Web.Controllers;

public sealed class DashboardController(ILeaderboardRepository leaderboardRepository) : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> LeaderboardData(CancellationToken cancellationToken)
    {
        var leaderboard = await leaderboardRepository.GetCategoryLeaderboardAsync(cancellationToken);
        return Json(leaderboard);
    }
}
