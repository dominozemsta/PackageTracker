namespace PackageTracker.Core.Entities;

public class CarrierService
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public ICollection<Carrier> Carriers { get; set; } = new List<Carrier>();
}