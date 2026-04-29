using Microsoft.AspNetCore.Mvc;
using PackageTracker.Core.Interfaces.Repositories; 
using PackageTracker.Core.DTOs;
using AutoMapper;
using PackageTracker.Core.Entities;
using System.Collections.Generic;

namespace PackageTracker.Api.Controllers

{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/packages")]
    public class PackagesController : ControllerBase
    {
        private readonly IPackageRepository _packageRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<PackagesController> _logger;

        public PackagesController(
            IPackageRepository packageRepository,
            IMapper mapper,
            ILogger<PackagesController> logger)
        {
            _packageRepository = packageRepository;
            _mapper = mapper;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PackageDto>>> GetPackages()
        {
            var packages = await _packageRepository.GetAllAsync();
            return Ok(_mapper.Map<IEnumerable<PackageDto>>(packages));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PackageDto>> GetPackage(int id)
        {
            var package = await _packageRepository.GetByIdAsync(id);
            if (package == null)
                return NotFound();

            return Ok(_mapper.Map<PackageDto>(package));
        }

        [HttpGet("track/{trackingNumber}")]
        public async Task<ActionResult<PackageDto>> TrackPackage(string trackingNumber)
        {
            var package = await _packageRepository.GetByTrackingNumberAsync(trackingNumber);
            if (package == null)
                return NotFound();

            return Ok(_mapper.Map<PackageDto>(package));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePackage(int id)
        {
            await _packageRepository.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("{id}/history")]
        public async Task<ActionResult<IEnumerable<StatusHistoryDto>>> GetStatusHistory(int id)
        {
            var history = await _packageRepository.GetStatusHistoryAsync(id);
            return Ok(_mapper.Map<IEnumerable<StatusHistoryDto>>(history));
        }
        [HttpPost]
        public async Task<Package> CreateAsync(CreatePackageDto createPackageDto)
        {
            using var scope = _logger.BeginScope(new Dictionary<string, object>

            {
                ["CarrierId"] = createPackageDto.CarrierId, 
                ["Operation"] = "CreatePackage"
            });
            
            _logger.LogInformation("Creating new package");
            
            var newPackage = _mapper.Map<Package>(createPackageDto);

            newPackage.StatusId = 1;
            newPackage.UserId = 1;
            newPackage.CreatedAt = DateTime.UtcNow;
            newPackage.TrackingNumber = "PKG-" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
            
            var result = await _packageRepository.AddAsync(newPackage);
            _logger.LogInformation("Package {TrackingNumber} created successfully", result.TrackingNumber);
            return result;
        }
    }
}