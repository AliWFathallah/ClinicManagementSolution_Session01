using AutoMapper;
using ClinicManagement.DTOs.Doctors;
using ClinicManagement.Entities;
using ClinicManagement.Exceptions;
using ClinicManagement.Repositories.Interfaces;
using ClinicManagement.Services.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ClinicManagement.Services.Classes
{
    public class DoctorService : IDoctorService
    {
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly IGenericRepository<Doctor> _doctorRepository;
        private readonly IMapper _mapper;

        public DoctorService(IAppointmentRepository appointmentRepository, IGenericRepository<Doctor> doctorRepository, IMapper mapper)
        {
            _appointmentRepository = appointmentRepository;
            _doctorRepository = doctorRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
        {
            var doctors = await _doctorRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<DoctorDto>>(doctors);
        }

        public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<DoctorDto> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default)
        {
            if (await _doctorRepository.AnyAsync(p => p.Phone == dto.Phone, ct))
                throw new ConflictException($"A Doctor With The Phone: {dto.Phone} Already Exists");

            if (await _doctorRepository.AnyAsync(p => p.Email == dto.Email, ct))
                throw new ConflictException($"A Doctor With The Email: {dto.Email} Already Exists");


            var doctor = _mapper.Map<Doctor>(dto);
            await _doctorRepository.AddAsync(doctor, ct);
            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null) return false;

            if(await _doctorRepository.AnyAsync(d => d.Email == dto.Email && d.Id != id, ct))
                throw new ConflictException($"A Doctor With The Email: {dto.Email} Already Exists");

            if (await _doctorRepository.AnyAsync(d => d.Phone == dto.Phone && d.Id != id, ct))
                throw new ConflictException($"A Doctor With The Phone: {dto.Phone} Already Exists");

            _mapper.Map(dto, doctor);
            await _doctorRepository.UpdateAsync(doctor, ct);
            return true;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if(doctor is null) return false;

            if (await _appointmentRepository.DoctorHasUpcomingAppointmentsAsync(id, ct))
                throw new ConflictException($"Doctor with id {id} has upcoming appointments and cannot be removed");

            var result = await _doctorRepository.DeleteAsync(doctor, ct) > 0;
            return result;
        }

    }
}
