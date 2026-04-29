using Microsoft.EntityFrameworkCore;
using PackageTracker.Core.Data;
using PackageTracker.Core.Entities;
using PackageTracker.Core.Interfaces.Repositories;


namespace PackageTracker.Core.Repositories.EF;

public class EfPackageRepository : EfRepository<Package>, IPackageRepository
{
    public EfPackageRepository(ApplicationDbContext context) : base(context) { }

    public async Task<Package?> GetByTrackingNumberAsync(string trackingNumber)
    {
        return await _context.Packages
            .Include(p => p.Status)
            .Include(p => p.Carrier)
            .FirstOrDefaultAsync(p => p.TrackingNumber == trackingNumber);
    }

    public async Task<IEnumerable<Package>> GetByUserIdAsync(int userId)
    {
        return await _context.Packages
            .Where(p => p.UserId == userId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Package>> GetByCarrierIdAsync(int carrierId)
    {
        return await _context.Packages
            .Where(p => p.CarrierId == carrierId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Package>> GetByStatusAsync(string statusName)
    {
        return await _context.Packages
            .Include(p => p.Status)
            .Where(p => p.Status.Name == statusName)
            .ToListAsync();
    }

    public async Task UpdateStatusAsync(int id, string statusName, string? notes = null)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var package = await _context.Packages.FindAsync(id);
            var status = await _context.PackageStatuses.FirstOrDefaultAsync(s => s.Name == statusName);

            if (package != null && status != null)
            {
                package.StatusId = status.Id;
                package.UpdatedAt = DateTime.UtcNow;

                var history = new PackageStatusHistory
                {
                    PackageId = package.Id,
                    StatusId = status.Id,
                    Timestamp = DateTime.UtcNow,
                    Notes = notes
                };

                await _context.PackageStatusHistories.AddAsync(history);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<IEnumerable<PackageStatusHistory>> GetStatusHistoryAsync(int packageId)
    {
        return await _context.PackageStatusHistories
            .Include(h => h.Status)
            .Where(h => h.PackageId == packageId)
            .OrderByDescending(h => h.Timestamp)
            .ToListAsync();
    }
}