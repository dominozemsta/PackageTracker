namespace PackageTracker.Core.Entities;

public class PackageStatusHistory
{
    public int Id { get; set; }
    public int PackageId { get; set; }
    public int StatusId { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.Now;
    public string? Notes { get; set; }
    public virtual PackageStatus Status { get; set; } = null!;
    public virtual Package Package { get; set; } = null!;
}