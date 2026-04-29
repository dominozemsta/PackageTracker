using System;
using System.Collections.Generic;

namespace PackageTracker.Core.Entities;

public class Package
{

    public int Id { get; set; }
    
    public string TrackingNumber { get; set; } = string.Empty;
    public string RecipientAddress { get; set; } = string.Empty;
    public string SenderAddress { get; set; } = string.Empty;
    
    public double Weight { get; set; }
    public double Length { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }


    public int StatusId { get; set; }
    public int CarrierId { get; set; }
    public int UserId { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }


    public virtual PackageStatus Status { get; set; } = null!;
    public virtual Carrier Carrier { get; set; } = null!;
    public virtual User User { get; set; } = null!;

  
    public virtual ICollection<PackageStatusHistory> StatusHistory { get; set; } = new List<PackageStatusHistory>();
}