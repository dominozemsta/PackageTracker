using Microsoft.AspNetCore.Mvc;
using PackageTracker.Core.Interfaces.Repositories;
using PackageTracker.Core.DTOs;
using AutoMapper;


namespace PackageTracker.Api.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/carriers")]
    public class CarriersController : ControllerBase
    {
        private readonly ICarrierRepository _carrierRepository;
        private readonly IMapper _mapper;

        public CarriersController(ICarrierRepository carrierRepository, IMapper mapper)
        {
            _carrierRepository = carrierRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CarrierDto>>> GetCarriers()
        {
            var carriers = await _carrierRepository.GetAllAsync();
            return Ok(_mapper.Map<IEnumerable<CarrierDto>>(carriers));
        }
        
    }
}