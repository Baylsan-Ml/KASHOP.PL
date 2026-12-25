using KASHOP.PL.Utils;

namespace KASHOP.PL.Extentions
{
    public static class SeerderExtentions
    {
        public static async Task SeedDatabaseAsync(this WebApplication app)
        {
            using (var scope = app.Services.CreateScope())
            {
                var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

                var services = scope.ServiceProvider;

                try
                {
                    var seeders = services.GetServices<IISeedData>();
                    foreach (var seeder in seeders)
                    {
                        seeder.DataSeed().Wait();
                    }
                }
                catch(Exception ex)
                {
                    logger.LogCritical(ex, "Database seeding fsiled .. application will stop");
                    throw;
                }

                
            }
        }
    }
}
