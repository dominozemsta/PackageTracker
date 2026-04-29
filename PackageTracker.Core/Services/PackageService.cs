using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using PackageTracker.Core.DTOs;
using PackageTracker.Core.Entities;
using PackageTracker.Core.Interfaces.Repositories;

namespace PackageTracker.Core.Services;

public class PackageService
{
    private readonly IPackageRepository _packageRepository;
    private readonly ILogger<PackageService> _logger;

    public PackageService(IPackageRepository packageRepository, ILogger<PackageService> logger)
    {
        _packageRepository = packageRepository;
        _logger = logger;
    }

    public async Task<Package?> GetByIdAsync(int id)
    {
        _logger.LogInformation("Getting package of id: {Id}", id);
        return await _packageRepository.GetByIdAsync(id);
    }

    public async Task<Package> CreateAsync(CreatePackageDto dto)
    {
        var package = new Package
        {
            SenderAddress = dto.SenderAddress,
            RecipientAddress = dto.RecipientAddress,
            Weight = dto.Weight,
            CarrierId = dto.CarrierId,
            TrackingNumber = "TRK-" + Random.Shared.Next(100000, 999999)
        };

        _logger.LogInformation("creating package {TrackingNumber}", package.TrackingNumber);
        return await _packageRepository.AddAsync(package);
    }

    public async Task UpdateStatusAsync(int id, string status, string notes)
    {
        await _packageRepository.UpdateStatusAsync(id, status, notes);
        _logger.LogInformation("Updated package status {Id} to {Status}", id, status);
    }
}