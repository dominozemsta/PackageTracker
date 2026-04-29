using Microsoft.EntityFrameworkCore;
using PackageTracker.Core.Entities;

namespace PackageTracker.Core.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Package> Packages => Set<Package>();
    public DbSet<Carrier> Carriers => Set<Carrier>();
    public DbSet<CarrierService> CarrierServices => Set<CarrierService>();
    public DbSet<PackageStatus> PackageStatuses => Set<PackageStatus>();
    public DbSet<PackageStatusHistory> PackageStatusHistories => Set<PackageStatusHistory>();
  


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<PackageStatusHistory>()
            .HasOne(psh => psh.Package)
            .WithMany(p => p.StatusHistory)
            .HasForeignKey(psh => psh.PackageId)
            .OnDelete(DeleteBehavior.NoAction);
        
        modelBuilder.Entity<Carrier>()
            .HasMany(c => c.SupportedServices)
            .WithMany(s => s.Carriers)
            .UsingEntity(j => j.ToTable("CarrierSupportedServices"));
    }
}


