using PackageTracker.Core.Entities;

namespace PackageTracker.Core.Interfaces.Repositories;

public interface IPackageRepository : IRepository<Package>
{
    Task<IEnumerable<Package>> GetByUserIdAsync(int userId);
    Task<IEnumerable<Package>> GetByCarrierIdAsync(int carrierId);
    Task<IEnumerable<Package>> GetByStatusAsync(string status);
    Task<Package?> GetByTrackingNumberAsync(string trackingNumber);
    Task UpdateStatusAsync(int id, string status, string? notes = null);
    Task<IEnumerable<PackageStatusHistory>> GetStatusHistoryAsync(int packageId);
    
}