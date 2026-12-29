using ClinicManagement.Entities;

namespace ClinicManagement.Repositories.Interfaces
{
    public interface IPatientRepository : IGenericRepository<Patient>
    {

        Task<Patient?> GetPatientAppointmentHistory(int patientId, CancellationToken ct = default);
    }
}
