namespace PackageTracker.Core.DTOs;

public record PackageDto(int Id, string TrackingNumber, string Status, string SenderAddress, string RecipientAddress);
public record CreatePackageDto(string SenderAddress, string RecipientAddress, double Weight, int CarrierId);
public record UpdatePackageDto(string SenderAddress, string RecipientAddress, double Weight);
public record UpdateStatusDto(string Status, string Notes);        
public record StatusHistoryDto(string Status, DateTime Timestamp, string Notes); 
public record CarrierDto(int Id, string Name, string Email, bool IsActive);
public record UserDto(int Id, string Username, string Email, string Address);

