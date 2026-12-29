using ClinicManagement.DTOs.Appointments;
using ClinicManagement.Entities;

namespace ClinicManagement.Repositories.Interfaces
{
    public interface IAppointmentRepository : IGenericRepository<Appointment>
    {
        Task<bool> HasDoctorOverlap(int doctorId, DateTime start, DateTime end, CancellationToken ct = default);
        Task<bool> HasPatientOverlap(int patientId, DateTime start, DateTime end, CancellationToken ct = default);
        Task<IEnumerable<Appointment>> SearchAsync(int? doctorId, DateOnly? date, CancellationToken ct = default);
        Task<Appointment?> GetByIdWithDetailsAsync(int appointmentId, CancellationToken ct = default);
        Task<bool> PatientHasAppointmentsAsync(int patientId, CancellationToken ct = default);
        Task<bool> DoctorHasUpcomingAppointmentsAsync(int doctorId, CancellationToken ct = default);
    }
}
