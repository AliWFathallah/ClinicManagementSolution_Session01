using ClinicManagement.Contexts;
using ClinicManagement.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ClinicManagement.DataSeeding
{
    public class ClinicDataSeeder
    {
        public static async Task SeedAsync(ClinicDbContext clinicDbContext , string filespath, ILogger logger, CancellationToken ct = default)
        {
            if(!await clinicDbContext.Clinics.AnyAsync())
            {
                var clinics = LoadFromJSON<Clinic>(filespath, "clinics.json");
                clinicDbContext.AddRange(clinics);
                logger.LogInformation($"Seeded {clinics.Count} Clincs");
            }
            if (clinicDbContext.ChangeTracker.HasChanges())
            {
                await clinicDbContext.SaveChangesAsync(ct);
            }
        }

        public static List<T> LoadFromJSON<T>(string folder, string fileName)
        {
            var path = Path.Combine(folder, fileName);
            if (!File.Exists(path))
                throw new FileNotFoundException($"Seed File not Found: {path}");

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            options.Converters.Add(new JsonStringEnumConverter());

            return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path), options) ?? [];
        }
    }
}
