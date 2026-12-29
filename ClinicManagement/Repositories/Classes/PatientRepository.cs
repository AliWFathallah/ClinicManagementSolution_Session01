using ClinicManagement.Contexts;
using ClinicManagement.Entities;
using ClinicManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Repositories.Classes
{
    public class PatientRepository : GenericRepository<Patient>, IPatientRepository
    {

        public PatientRepository(ClinicDbContext dbContext):base(dbContext)
        {
        }
        public async Task<Patient?> GetPatientAppointmentHistory(int patientId, CancellationToken ct = default)
        {
            var patient = _Set.Include(p => p.Appointments).ThenInclude(a => a.Doctor).ThenInclude(d => d.Clinic)
                .AsNoTracking().FirstOrDefaultAsync(p => p.Id == patientId, ct);

            return await patient;

        }
    }
}
