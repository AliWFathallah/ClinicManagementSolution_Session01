using ClinicManagement.Contexts;
using ClinicManagement.Entities;
using ClinicManagement.Enums;
using ClinicManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Repositories.Classes
{
    public class AppointmentRepository : GenericRepository<Appointment>, IAppointmentRepository
    {


        public AppointmentRepository(ClinicDbContext dbContext):base(dbContext)
        {

        }

        public Task<bool> HasDoctorOverlap(int doctorId, DateTime start, DateTime end, CancellationToken ct = default)
        {
            return _Set.AnyAsync(
                a => a.DoctorId == doctorId
                && a.StartTime < end
                && a.EndTime > start, ct
                );
        }

        public Task<bool> HasPatientOverlap(int patientId, DateTime start, DateTime end, CancellationToken ct = default)
        {
            return _Set.AnyAsync(
                a => a.PatientId == patientId
                && a.Status == AppointmentStatus.Scheduled
                && a.StartTime < end
                && a.EndTime > start, ct
                );
        }

        public Task<Appointment?> GetByIdWithDetailsAsync(int appointmentId, CancellationToken ct = default)
        {
            return _Set.Include(a => a.Patient).Include(a => a.Doctor).ThenInclude(d => d.Clinic)
                .FirstOrDefaultAsync(a => a.Id == appointmentId, ct);
        }


        public async Task<IEnumerable<Appointment>> SearchAsync(int? doctorId, DateOnly? date, CancellationToken ct = default)
        {
            var query = _Set.Include(a => a.Patient).Include(a => a.Doctor)
                .ThenInclude(a => a.Clinic).AsNoTracking();

            if(doctorId is not null)
            {
                query = query.Where(a => a.DoctorId == doctorId);
            }

            if(date is not null)
            {
                var from = date.Value.ToDateTime(TimeOnly.MinValue);
                var to = from.AddDays(1);

                query = query.Where(a => a.StartTime >= from && a.EndTime < to);
            }

            return await query.OrderBy(a => a.StartTime).ToListAsync(ct);

        }

        public async Task<bool> PatientHasAppointmentsAsync(int patientId, CancellationToken ct = default)
        {
            return await _Set.AnyAsync(a => a.PatientId == patientId, ct);
        }

        public async Task<bool> DoctorHasUpcomingAppointmentsAsync(int doctorId, CancellationToken ct = default)
        {
            return await _Set.AnyAsync(a => a.DoctorId == doctorId && a.Status == AppointmentStatus.Scheduled, ct);
        }
    }
}
