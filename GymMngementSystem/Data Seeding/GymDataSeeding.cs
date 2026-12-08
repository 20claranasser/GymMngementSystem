using GymMangmentSystem.Entities;
using GymMngementSystem.Contexts;
using System.Text.Json;

namespace GymMangmentSystem.Data_Seeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymDbContext dbContext, string seedPath, CancellationToken ct = default)
        {
            try
            {
                if (!dbContext.Plans.Any())
                {
                    // Seed plans
                    // Read plans From Json File 'plans. json'

                    var plans = LoadDataFromJsonFile<Plan>("plans. json", seedPath);

                    dbContext.Plans.AddRange(plans);
                    await dbContext.SaveChangesAsync(ct);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private static IEnumerable<T> LoadDataFromJsonFile<T>(string fileName, string folderPath)
        {
            var filePath = Path.Combine(fileName, folderPath);

            if (!File.Exists(filePath))
            {

                throw new FileNotFoundException($"Seed File not found: {filePath}");
            }

           var jsonData = File.ReadAllText(filePath);

            // Deserialize the JSON data into a list of objects of type T
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };

            return JsonSerializer.Deserialize<IEnumerable<T>>(jsonData)?? [];
        }
    }
}
