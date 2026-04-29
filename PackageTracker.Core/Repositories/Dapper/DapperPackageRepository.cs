
using Dapper;
using Microsoft.Extensions.Configuration;
using PackageTracker.Core.Entities;
using PackageTracker.Core.Interfaces.Repositories;

namespace PackageTracker.Core.Repositories.Dapper
{
    public class DapperPackageRepository : DapperRepository, IPackageRepository
    {
        public DapperPackageRepository(IConfiguration configuration) : base(configuration) { }

        public async Task<IEnumerable<Package>> GetAllAsync()
        {
            const string sql = @"SELECT p.*, s.* FROM Packages p INNER JOIN PackageStatuses s ON p.StatusId = s.Id";
            
            using var connection = CreateConnection();
            return await connection.QueryAsync<Package, PackageStatus, Package>(
                sql,
                (package, status) => { package.Status = status; return package; }
                );
        }

        public async Task<Package?> GetByIdAsync(int id)
        {
            const string sql =
                @"SELECT p.*, s.* FROM Packages p INNER JOIN PackageStatuses s ON p.StatusId = s.Id WHERE p.Id = @Id";
            
            using var connection = CreateConnection();
            var results = await connection.QueryAsync<Package, PackageStatus, Package>(sql,
                (package, status) =>
                {
                    package.Status = status;
                    return package;
                },
                new { Id = id });
            return results.FirstOrDefault();
        }

        public async Task<Package> AddAsync(Package entity)
        {
            const string sql = @"
                INSERT INTO Packages (Id, TrackingNumber, StatusId, Weight, Length, Width, Height, 
                                    RecipientAddress, SenderAddress, CarrierId, UserId, ServiceType, CreatedAt, UpdatedAt)
                VALUES (@Id, @TrackingNumber, @StatusId, @Weight, @Length, @Width, @Height, 
                        @RecipientAddress, @SenderAddress, @CarrierId, @UserId, @ServiceType, @CreatedAt, @UpdatedAt)";
            
            using var connection = CreateConnection();
            await connection.ExecuteAsync(sql, entity);
            return entity;
        }

        public async Task UpdateAsync(Package entity)
        {
            const string sql = @"
                UPDATE Packages SET 
                    Weight = @Weight, Length = @Length, Width = @Width, Height = @Height,
                    RecipientAddress = @RecipientAddress, SenderAddress = @SenderAddress,
                    UpdatedAt = GETDATE()
                WHERE Id = @Id";
            
            using var connection = CreateConnection();
            await connection.ExecuteAsync(sql, entity);
        }

        public async Task DeleteAsync(int id)
        {
            using var connection = CreateConnection();
            await connection.ExecuteAsync($"DELETE FROM Packages WHERE Id = @Id", new { Id = id });
        }

        public async Task<IEnumerable<Package>> GetByUserIdAsync(int userId)
        {
            const string sql = "SELECT * FROM Packages WHERE UserId = @UserId";
            using var connection = CreateConnection();
            return await connection.QueryAsync<Package>(sql, new { UserId = userId });
        }

        public async Task<IEnumerable<Package>> GetByCarrierIdAsync(int carrierId)
        {
            const string sql = "SELECT * FROM Packages WHERE CarrierId = @CarrierId";
            using var connection = CreateConnection();
            return await connection.QueryAsync<Package>(sql, new { CarrierId = carrierId });
        }

        public async Task<IEnumerable<Package>> GetByStatusAsync(string statusName)
        {
            const string sql = @"SELECT p.* FROM Packages p INNER JOIN PackageStatuses s ON p.StatusId = s.Id where s.Name = @StatusName";
            using var connection = CreateConnection();
            return await connection.QueryAsync<Package>(sql, new { StatusName = statusName });
        }

        public async Task<Package?> GetByTrackingNumberAsync(string trackingNumber)
        {
            const string sql = "SELECT * FROM Packages WHERE TrackingNumber =  @TrackingNumber";
            using var connection = CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<Package>(sql, new { TrackingNumber = trackingNumber });
        }

        public async Task UpdateStatusAsync(int id, string statusName, string? notes = null)
        {
            using var connection = CreateConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                var statusId = await connection.QuerySingleAsync<int>(
                    "SELECT Id FROM PackageStatuses WHERE Name = @Name", new { Name = statusName }, transaction);

                await connection.ExecuteAsync(
                    "UPDATE Packages SET StatusId = @StatusId, UpdateAt = GETDATE() WHERE Id = @Id",
                    new { Id = id, StatusId = statusId }, transaction);

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<IEnumerable<PackageStatusHistory>> GetStatusHistoryAsync(int packageId)
        {
            const string sql = $"SELECT * FROM {nameof(PackageStatusHistory)} WHERE PackageId = @PackageId ORDER BY Timestamp DESC";
            using var connection = CreateConnection();
            return await connection.QueryAsync<PackageStatusHistory>(sql, new { PackageId = packageId });
        }
    }
}