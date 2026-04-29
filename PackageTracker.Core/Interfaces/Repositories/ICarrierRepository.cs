using PackageTracker.Core.Entities;

namespace PackageTracker.Core.Interfaces.Repositories;

public interface ICarrierRepository : IRepository<Carrier>
{
    Task<IEnumerable<Carrier>> GetActiveCarriersAsync();
    Task<IEnumerable<CarrierService>> GetServicesByCarrierIdAsync(int carrierId);
}