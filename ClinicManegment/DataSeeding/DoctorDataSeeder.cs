using ClinicManagement.Contexts;
using ClinicManagement.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ClinicManagement.DataSeeding
{
    public class DoctorDataSeeder
    {
        public static async Task SeedAsync(ClinicDbContext dbContext, string filePath, ILogger logger, CancellationToken ct = default)
        {
            if (!await dbContext.Doctors.AnyAsync(ct))
            {
                var doctors = LoadFromJson<Doctor>(filePath, "doctors.json");
                dbContext.Doctors.AddRange(doctors);

                logger.LogInformation($"Seeded {doctors.Count} doctors");
            }

            if (dbContext.ChangeTracker.HasChanges())
                await dbContext.SaveChangesAsync(ct);
        }

        private static List<T> LoadFromJson<T>(string folder, string fileName)
        {
            var path = Path.Combine(folder, fileName);

            if (!File.Exists(path))
            {
                throw new FileNotFoundException($"Seed file not found: {path}");
            }

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            options.Converters.Add(new JsonStringEnumConverter());

            return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path), options) ?? [];
        }
    }
}
