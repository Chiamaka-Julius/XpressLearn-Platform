using XpressLearn.Web.Models;

namespace XpressLearn.Web.Repositories;

public interface ILeaderboardRepository
{
    Task<IReadOnlyList<LeaderboardEntry>> GetCategoryLeaderboardAsync(CancellationToken cancellationToken = default);
}
