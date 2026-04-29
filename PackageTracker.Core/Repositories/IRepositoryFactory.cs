
using PackageTracker.Core.Interfaces.Repositories;

namespace PackageTracker.Core.Repositories;

public interface IRepositoryFactory
{
    IPackageRepository CreatePackageRepository();
    ICarrierRepository CreateCarrierRepository();
    IUserRepository CreateUserRepository();
}