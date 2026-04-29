using Dapper;
using Microsoft.Extensions.Configuration;
using PackageTracker.Core.Entities;
using PackageTracker.Core.Interfaces.Repositories;

namespace PackageTracker.Core.Repositories.Dapper;

public class DapperCarrierRepository(IConfiguration configuration) 
    : DapperRepository(configuration), ICarrierRepository
{
    public async Task<IEnumerable<Carrier>> GetAllAsync()
    {
        const string sql = "SELECT * FROM Carriers";
        using var connection = CreateConnection();
        return await connection.QueryAsync<Carrier>(sql);
    }

    public async Task<Carrier?> GetByIdAsync(int id)
    {
        const string sql = "SELECT * FROM Carriers WHERE Id = @Id";
        using var connection = CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<Carrier>(sql, new { Id = id });
    }

    public async Task<Carrier> AddAsync(Carrier entity)
    {
        const string sql = @"
            INSERT INTO Carriers (Name, Email, PhoneNumber, IsActive)
            VALUES (@Name, @Email, @PhoneNumber, @IsActive);
            SELECT CAST(SCOPE_IDENTITY() as int);";
        
        using var connection = CreateConnection();
        var id = await connection.QuerySingleAsync<int>(sql, entity);
        entity.Id = id;
        return entity;
    }

    public async Task UpdateAsync(Carrier entity)
    {
        const string sql = @"
            UPDATE Carriers 
            SET Name = @Name, Email = @Email, PhoneNumber = @PhoneNumber, IsActive = @IsActive 
            WHERE Id = @Id";
        
        using var connection = CreateConnection();
        await connection.ExecuteAsync(sql, entity);
    }

    public async Task DeleteAsync(int id)
    {
        const string sql = "DELETE FROM Carriers WHERE Id = @Id";
        using var connection = CreateConnection();
        await connection.ExecuteAsync(sql, new { Id = id });
    }
    

    public async Task<IEnumerable<Carrier>> GetActiveCarriersAsync()
    {
        const string sql = "SELECT * FROM Carriers WHERE IsActive = 1";
        using var connection = CreateConnection();
        return await connection.QueryAsync<Carrier>(sql);
    }

    public async Task<IEnumerable<CarrierService>> GetServicesByCarrierIdAsync(int carrierId)
    {
        const string sql = @"
            SELECT cs.* FROM CarrierServices cs
            INNER JOIN CarrierSupportedServices css ON cs.Id = css.ServiceId
            WHERE css.CarrierId = @CarrierId";
            
        using var connection = CreateConnection();
        return await connection.QueryAsync<CarrierService>(sql, new { CarrierId = carrierId });
    }
}