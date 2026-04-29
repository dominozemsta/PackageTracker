using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace PackageTracker.Core.Repositories.Dapper
{
    public abstract class DapperRepository
    {
        protected string ConnectionString { get; }

        protected DapperRepository(IConfiguration configuration)
        {
            ConnectionString = configuration.GetConnectionString("DefaultConnection") 
                               ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }

        protected IDbConnection CreateConnection() => new SqlConnection(ConnectionString);
    }
}