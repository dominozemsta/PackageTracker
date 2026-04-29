using Microsoft.EntityFrameworkCore;
using PackageTracker.Core.Data;
using PackageTracker.Core.Entities;
using PackageTracker.Core.Interfaces.Repositories;

namespace PackageTracker.Core.Repositories.EF;

public class EfCarrierRepository : EfRepository<Carrier>, ICarrierRepository
{
    public EfCarrierRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Carrier>> GetActiveCarriersAsync()
    {
        return await _context.Carriers
            .Where(c => c.IsActive)
            .ToListAsync();
    }


    public async Task<IEnumerable<CarrierService>> GetServicesByCarrierIdAsync(int carrierId)
    {
        var carrier = await _context.Carriers
            .Include(c => c.SupportedServices)
            .FirstOrDefaultAsync(c => c.Id == carrierId);

        return carrier?.SupportedServices ?? new List<CarrierService>();
    }
}