using AutoMapper;
using PackageTracker.Core.Entities;
using PackageTracker.Core.DTOs;

namespace PackageTracker.Core.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Carrier, CarrierDto>();
        CreateMap<Package, PackageDto>();
        CreateMap<CreatePackageDto, Package>();
        CreateMap<User, UserDto>();
    }
}