using PlatformService.Models;

namespace PlatformService.Data.Repo.Interfaces;

public interface IPlatformRepository
{
    Task<bool> SaveChangesAsync();
    Task<IEnumerable<Platform>> GetAllAsync();
    Task<Platform> GetByIdAsync(int id);
    Task CreatePlatformAsync(Platform platform);
}