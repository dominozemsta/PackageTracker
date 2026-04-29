namespace PackageTracker.Core.Entities;

public class Carrier
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public bool IsActive { get; set; }
    public virtual ICollection<CarrierService> SupportedServices { get; set; } = new List<CarrierService>();
}