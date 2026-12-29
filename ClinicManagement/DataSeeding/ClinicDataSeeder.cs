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
            if(!await clinicDbContext.Doctors.AnyAsync())
            {
                var doctors = LoadFromJSON<Doctor>(filespath, "doctors.json");
                clinicDbContext.AddRange(doctors);
                logger.LogInformation($"Seeded {doctors.Count} Doctors");
            }
            if(!await clinicDbContext.Patients.AnyAsync())
            {
                var patients = LoadFromJSON<Patient>(filespath, "patients.json");
                clinicDbContext.AddRange(patients);
                logger.LogInformation($"Seeded {patients.Count} Patients");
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
