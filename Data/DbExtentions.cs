using PlatformService.Models;
namespace PlatformService.Data;

public static class DbExtentions
{
    public static async Task<IApplicationBuilder> PrepareDb(this IApplicationBuilder applicationBuilder)
    {
        using (var service = applicationBuilder.ApplicationServices.CreateScope())
        {
            var dbContext = service.ServiceProvider.GetService<AppDbContext>();
            if (dbContext != null)
            {
                await Seed(dbContext);
            }

            return applicationBuilder;
        }
    }


    private static async Task Seed(AppDbContext dbContext)
    {
        if (dbContext.Platforms.Any())
        {
            Console.WriteLine("--> DB already has data, skip seeding...");
            return;
        }

        Console.WriteLine("--> Seeding DB...");
        await dbContext.Platforms.AddRangeAsync(
            new Platform()
            {
                Name = "Platform1",
                Publisher = "Microsoft",
                Cost = "Free"
            },
            new Platform()
            {
                Name = "Platform2",
                Publisher = "SQL",
                Cost = "300"
            },
            new Platform()
            {
                Name = "Platform3",
                Publisher = "Kubernetes",
                Cost = "500"
            }
        );

        await dbContext.SaveChangesAsync();
    }
}