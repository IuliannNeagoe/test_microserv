using Microsoft.EntityFrameworkCore;
using PlatformService.Data.Repo.Interfaces;
using PlatformService.Models;

namespace PlatformService.Data.Repo;

public class PlatformRepository : IPlatformRepository
{
    private readonly AppDbContext _dbContext;

    public PlatformRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task CreatePlatformAsync(Platform platform)
    {
        if (platform == null)
        {
            throw new ArgumentNullException(nameof(platform));
        }

        await _dbContext.Platforms.AddAsync(platform);
        await SaveChangesAsync();
    }

    public async Task<IEnumerable<Platform>> GetAllAsync()
        => await _dbContext.Platforms.ToListAsync();

    public async Task<Platform> GetByIdAsync(int id)
        => await _dbContext.Platforms.FirstOrDefaultAsync(p => p.Id == id);
    

    public async Task<bool> SaveChangesAsync() =>
         await _dbContext.SaveChangesAsync() >= 0;
    
}
