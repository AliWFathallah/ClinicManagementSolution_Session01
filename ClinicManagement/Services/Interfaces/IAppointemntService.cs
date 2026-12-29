using ClinicManagement.DTOs.Appointments;

namespace ClinicManagement.Services.Interfaces
{
    public interface IAppointemntService
    {
        //SearchAsync --> IEnumerable<AppointmentDto> (filterationQuery)
        Task<IEnumerable<AppointmentDto>> SearchAsync(AppointmentQueryParameters query, CancellationToken ct = default);


        //GetByIdAsync --> AppointmentDto? (id)
        Task<AppointmentDto?> GetByIdAsync(int id,  CancellationToken ct = default);


        //CreateAsync --> AppointmentDto (CreateAppointmentDto)
        Task<AppointmentDto> CreateAsync(CreateAppointmentDto dto, CancellationToken ct = default);


        //CancelAsync --> bool (id)
        Task<bool> CancelAsync(int id, CancellationToken ct = default);

    }
}
