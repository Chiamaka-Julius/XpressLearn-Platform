using System.Data;
using Dapper;
using XpressLearn.Web.Infrastructure.Data;
using XpressLearn.Web.Models;

namespace XpressLearn.Web.Repositories;

public sealed class LeaderboardRepository(IDbConnectionFactory connectionFactory) : ILeaderboardRepository
{
    public async Task<IReadOnlyList<LeaderboardEntry>> GetCategoryLeaderboardAsync(CancellationToken cancellationToken = default)
    {
        using var connection = connectionFactory.CreateConnection();
        var command = new CommandDefinition(
            StoredProcedures.GetCategoryLeaderboard,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        var leaderboard = await connection.QueryAsync<LeaderboardEntry>(command);
        return leaderboard.ToList();
    }
}
