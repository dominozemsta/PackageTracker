
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using FluentAssertions;
using PackageTracker.Core.DTOs;
using PackageTracker.Core.Entities;
using PackageTracker.Core.Interfaces.Repositories;
using PackageTracker.Core.Services;

namespace PackageTracker.Tests;

public class PackageServiceTests
{
    private readonly Mock<IPackageRepository> _packageRepositoryMock;
    private readonly Mock<ILogger<PackageService>> _loggerMock;
    private readonly PackageService _sut; 

    public PackageServiceTests()
    {
        _packageRepositoryMock = new Mock<IPackageRepository>();
        _loggerMock = new Mock<ILogger<PackageService>>();
        
        
        _sut = new PackageService(_packageRepositoryMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingId_ShouldReturnPackage()
    {
      
        int packageId = 1; 
        var expectedPackage = new Package { Id = packageId, TrackingNumber = "TRK-123" };
        
        _packageRepositoryMock.Setup(repo => repo.GetByIdAsync(packageId))
            .ReturnsAsync(expectedPackage);
        
       
        var result = await _sut.GetByIdAsync(packageId);

       
        result.Should().NotBeNull();
        result.Id.Should().Be(packageId);
        result.TrackingNumber.Should().Be("TRK-123");
    }

    [Fact]
    public async Task CreateAsync_ValidDto_ShouldCreateAndReturnPackage()
    {
        
        var createDto = new CreatePackageDto(
            "123 Maple Ave, New York", 
            "456 Oak St, London", 
            2.5, 
            10
        );

        var createdPackage = new Package
        {
            Id = 5,
            TrackingNumber = "TRK-999",
            Weight = createDto.Weight,
            CarrierId = createDto.CarrierId,
            SenderAddress = createDto.SenderAddress,
            RecipientAddress = createDto.RecipientAddress
        };
        
        _packageRepositoryMock.Setup(repo => repo.AddAsync(It.IsAny<Package>()))
            .ReturnsAsync(createdPackage);
        
       
        var result = await _sut.CreateAsync(createDto);

       
        result.Should().NotBeNull();
        result.TrackingNumber.Should().Be("TRK-999");
        _packageRepositoryMock.Verify(repo => repo.AddAsync(It.IsAny<Package>()), Times.Once);
    }

    [Fact]
    public async Task UpdateStatusAsync_ValidIdAndStatus_ShouldUpdateStatus()
    {
       
        int packageId = 1;
        var status = "InTransit";
        var notes = "Package has left the sorting facility";
        
        _packageRepositoryMock.Setup(repo => repo.UpdateStatusAsync(packageId, status, notes))
            .Returns(Task.CompletedTask);
        
       
        await _sut.UpdateStatusAsync(packageId, status, notes);
        
        
        _packageRepositoryMock.Verify(repo => repo.UpdateStatusAsync(packageId, status, notes), Times.Once);
    }
}