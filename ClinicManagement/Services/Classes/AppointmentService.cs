using AutoMapper;
using ClinicManagement.DTOs.Appointments;
using ClinicManagement.Entities;
using ClinicManagement.Enums;
using ClinicManagement.Exceptions;
using ClinicManagement.Repositories.Interfaces;
using ClinicManagement.Services.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ClinicManagement.Services.Classes
{
    public class AppointmentService : IAppointemntService
    {
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly IDoctorRepository _doctorRepository;
        private readonly IGenericRepository<Patient> _patientRepository;
        private readonly IMapper _mapper;

        public AppointmentService(IAppointmentRepository appointmentRepository,
                                  IDoctorRepository doctorRepository, 
                                  IGenericRepository<Patient> patientRepository,
                                  IMapper mapper)
        {
           _appointmentRepository = appointmentRepository;
           _doctorRepository = doctorRepository;
           _patientRepository = patientRepository;
           _mapper = mapper;
        }



        public async Task<bool> CancelAsync(int id, CancellationToken ct = default)
        {
            var appoinment = await _appointmentRepository.GetByIdAsync(id, ct);
            if (appoinment is null)
                return false;


            if(appoinment.Status != AppointmentStatus.Scheduled)
                throw new ConflictException($"the appoinment is already {appoinment.Status} and cannot be cancelled");

            if(appoinment.StartTime <= DateTime.Now)
                throw new ConflictException($"the appoinment has already started and cannot be cancelled");


            appoinment.Status = AppointmentStatus.Cancelled;
            await _appointmentRepository.UpdateAsync(appoinment, ct);

            return true;
        }

        public async Task<AppointmentDto> CreateAsync(CreateAppointmentDto dto, CancellationToken ct = default)
        {
            // doctor must exist
            var doctor = await _doctorRepository.GetByIdWithClinicAsync(dto.DoctorId, ct)
                ?? throw new BadRequestException($"Doctor With id: {dto.DoctorId} doesnt exist");
            
            // patient must exist
            if(!await _patientRepository.AnyAsync(p => p.Id == dto.PatientId, ct))
                throw new BadRequestException($"Patient With id: {dto.PatientId} doesnt exist");

            // doctor clinic must be active
            if(!doctor.Clinic.IsActive)
                throw new ConflictException($"Clinc: {doctor.Clinic.Name} is not active");

            // doctor must be free in this time slot
            var end = dto.StartTime.AddMinutes(dto.DurationMinutes);

            if(await _appointmentRepository.HasDoctorOverlap(dto.DoctorId, dto.StartTime, end, ct))
                throw new ConflictException($"Doctor with id: {dto.DoctorId} already has an appoinment in the same time");


            // patient must be free in this time slot
            if (await _appointmentRepository.HasPatientOverlap(dto.PatientId, dto.StartTime, end, ct))
                throw new ConflictException($"Patient With id : {dto.PatientId} already has an appoinment in the same time");


            var appoinment = _mapper.Map<Appointment>(dto);

            await _appointmentRepository.AddAsync(appoinment, ct);


            var finalAppoinment = await _appointmentRepository.GetByIdWithDetailsAsync(appoinment.Id, ct);
            return _mapper.Map<AppointmentDto>(finalAppoinment);


        }

        public async Task<AppointmentDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var appointment = await _appointmentRepository.GetByIdWithDetailsAsync(id, ct);
            if (appointment == null)
                return null;

            return _mapper.Map<AppointmentDto>(appointment);
        }


        public async Task<IEnumerable<AppointmentDto>> SearchAsync(AppointmentQueryParameters query, CancellationToken ct = default)
        {
            var appointments = await _appointmentRepository.SearchAsync(query.DoctorId, query.Date, ct);
            return _mapper.Map<IEnumerable<AppointmentDto>>(appointments);
        }
    }
}
