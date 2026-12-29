using AutoMapper;
using ClinicManagement.DTOs.Appointments;
using ClinicManagement.DTOs.Patients;
using ClinicManagement.Entities;
using ClinicManagement.Exceptions;
using ClinicManagement.Repositories.Classes;
using ClinicManagement.Repositories.Interfaces;
using ClinicManagement.Services.Interfaces;

namespace ClinicManagement.Services.Classes
{
    public class PatientService : IPatientService
    {
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly IPatientRepository _patientRepository;
        private readonly IMapper _mapper;

        public PatientService(IAppointmentRepository appointmentRepository, IPatientRepository patientRepository, IMapper mapper)
        {
            _appointmentRepository = appointmentRepository;
            _patientRepository = patientRepository;
            _mapper = mapper;
        }

        public async Task<PatientDto> CreateAsync(CreatePatientDto dto, CancellationToken ct = default)
        {
            if (await _patientRepository.AnyAsync(p => p.Phone == dto.Phone, ct))
                throw new ConflictException($"A Patient With The Phone: {dto.Phone} Already Exists");

            var patient = _mapper.Map<Patient>(dto);
            await _patientRepository.AddAsync(patient, ct);
            return _mapper.Map<PatientDto>(patient);
        }


        public async Task<bool> UpdateAsync(int id, UpdatePatientDto dto, CancellationToken ct = default)
        {
            var patient = await _patientRepository.GetByIdAsync(id, ct);
            if (patient == null) return false;

            if(await _patientRepository.AnyAsync(p => p.Phone == dto.Phone && p.Id != id, ct))
                throw new ConflictException($"A Patient With The Phone: {dto.Phone} Already Exists");

            _mapper.Map(dto, patient);
            await _patientRepository.UpdateAsync(patient, ct);
            return true;

        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var patient = await _patientRepository.GetByIdAsync(id, ct);
            if(patient == null) return false;

            if (await _appointmentRepository.PatientHasAppointmentsAsync(id, ct))
                throw new ConflictException($"Patient with id {id} has appointments and cannot be removed");

            return await _patientRepository.DeleteAsync(patient, ct) > 0;
        }

        public async Task<IEnumerable<PatientDto>> GetAllAsync(CancellationToken ct = default)
        {
            var patients = await _patientRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<PatientDto>>(patients);
        }

        public async Task<PatientDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var patient = await _patientRepository.GetByIdAsync(id, ct);
            if(patient != null) return _mapper.Map<PatientDto>(patient);
            return null;
        }

        public async Task<IEnumerable<AppointmentDto>> GetPatientAppointments(int patientId, CancellationToken ct = default)
        {
            var patient = await _patientRepository.GetPatientAppointmentHistory(patientId, ct);
            if (patient is null) throw new NotFoundException($"The Patient with id: {patientId} is not found");

            var appointments = patient.Appointments;
            return _mapper.Map<IEnumerable<AppointmentDto>>(appointments);
        }

    }
}
