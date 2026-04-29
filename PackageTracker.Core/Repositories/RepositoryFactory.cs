using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PackageTracker.Core.Data;
using PackageTracker.Core.Interfaces.Repositories;
using PackageTracker.Core.Repositories.Dapper;
using PackageTracker.Core.Repositories.EF;

namespace PackageTracker.Core.Repositories;

public class RepositoryFactory : IRepositoryFactory
{
    private readonly IConfiguration _configuration;
    private readonly ILoggerFactory _loggerFactory;
    private readonly ApplicationDbContext _dbContext;
    private readonly string _dataAccessStrategy;

    public RepositoryFactory(
        IConfiguration configuration,
        ILoggerFactory loggerFactory,
        ApplicationDbContext dbContext)
    {
        _configuration = configuration;
        _loggerFactory = loggerFactory;
        _dbContext = dbContext;
        _dataAccessStrategy = configuration["DataAccess:Strategy"] ?? "EntityFramework";
    }

    public IPackageRepository CreatePackageRepository()
    {
        return _dataAccessStrategy.ToLower() switch
        {
            "dapper" => new DapperPackageRepository(_configuration),
            _ => new EfPackageRepository(_dbContext)
        };
    }

    public ICarrierRepository CreateCarrierRepository()
    {
        return _dataAccessStrategy.ToLower() switch
        {
            "dapper" => new DapperCarrierRepository(_configuration),
            _ => new EfCarrierRepository(_dbContext)
        };
    }

    public IUserRepository CreateUserRepository()
    {
        return _dataAccessStrategy.ToLower() switch
        {
            "dapper" => new DapperUserRepository(_configuration),
            _ => new EfUserRepository(_dbContext)
        };
    }
}