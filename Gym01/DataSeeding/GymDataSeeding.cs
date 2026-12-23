using Microsoft.EntityFrameworkCore;
using System.Runtime.Serialization.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Gym01.DataSeeding
{
    public static class GymDataSeeding //static bc I don't want to create objects from it
    {
        public static async Task SeedAsync(GymDbContext dbContext, string seedFilesPath, ILogger logger, CancellationToken ct = default)
        {
            try
            {
                if (!await dbContext.Plans.AnyAsync(ct))
                {
                    var plans = LoadDataFromJsonFile<Plan>("plans.json", seedFilesPath);
                    if (plans.Count > 0)
                    {
                        dbContext.Plans.AddRange(plans);
                        logger.LogInformation($"Seeded {plans.Count} plans");
                    }
                }

                if (dbContext.ChangeTracker.HasChanges())
                {
                    await dbContext.SaveChangesAsync(ct);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Gym Data Seeding Failed.");
            }
        }

        private static List<T> LoadDataFromJsonFile<T>(string fileName,string folderPath)
        {
            var filePath = Path.Combine(folderPath, fileName);

            if(!File.Exists(filePath))
                throw new FileNotFoundException($"Seed data file not found:{filePath}");
 
            var data = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            options.Converters.Add(new JsonStringEnumConverter());

            return JsonSerializer.Deserialize<List<T>>(data, options);
        }
    }
}
