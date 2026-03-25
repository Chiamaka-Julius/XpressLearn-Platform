using System.Data;
using Microsoft.Data.SqlClient;

namespace XpressLearn.Web.Infrastructure.Data;

public sealed class SqlConnectionFactory(IConfiguration configuration) : IDbConnectionFactory
{
    public IDbConnection CreateConnection()
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("The DefaultConnection connection string is missing.");

        return new SqlConnection(connectionString);
    }
}
