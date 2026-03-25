using System.Data;

namespace XpressLearn.Web.Infrastructure.Data;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}
