using AutoMapper;
using ClinicManagement.DTOs.Doctors;
using ClinicManagement.Entities;
using ClinicManagement.Exceptions;
using ClinicManagement.Repositories.Interfaces;
using ClinicManagement.Services.Interfaces;

namespace ClinicManagement.Services.Classes
{
    public class DoctorService : IDoctorService
    {
        private readonly IGenericRepository<Doctor> _doctorRepository;
        private readonly IGenericRepository<Clinic> _clinicRepository;
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly IMapper _mapper;

        public DoctorService(IGenericRepository<Doctor> doctorRepository,IGenericRepository<Clinic> clinicRepository,IAppointmentRepository appointmentRepository ,IMapper mapper)
        {
            _doctorRepository = doctorRepository;
            _clinicRepository = clinicRepository;
            _appointmentRepository = appointmentRepository;
            _mapper = mapper;
        }
        public async Task<DoctorDto?> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default)
        {
            if (await _doctorRepository.AnyAsync(d => d.FullName == dto.FullName, ct))
                throw new ConflictException($"Doctor with Name {dto.FullName} already Exists");

            var clinic = await _clinicRepository.GetByIdAsync(dto.ClinicId, ct);

            if (clinic is null) return null;

            var doctor = _mapper.Map<Doctor>(dto);

            await _doctorRepository.AddAsync(doctor, ct);

            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);

            if (doctor is null) return false;

            if (await _appointmentRepository.HasUpcomingAppointmentForDoctorAsync(id, DateTime.Now, ct))
                throw new ConflictException("This doctor cannot be deleted because they have upcoming appointments");

            var result = await _doctorRepository.DeleteAsync(doctor, ct);

            return result > 0;
        }

        public async Task<IEnumerable<DoctorDto>> GetAllAsync(int? clinicId, CancellationToken ct = default)
        {
            var doctors = await _doctorRepository.GetAllAsync(ct);

            if(clinicId.HasValue) 
                doctors = doctors.Where(d => d.ClinicId == clinicId.Value);

            return _mapper.Map<IEnumerable<DoctorDto>>(doctors);
        }

        public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);

            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);

            if (doctor is null) return false;
            
            if (await _doctorRepository.AnyAsync(d => d.FullName == dto.FullName, ct))
                throw new ConflictException($"Doctor with Name {dto.FullName} already Exists");

            var clinic = await _clinicRepository.GetByIdAsync(dto.ClinicId, ct);

            if (clinic is null) return false;

            _mapper.Map(dto, doctor);

            var result = await _doctorRepository.UpdateAsync(doctor, ct);

            return result > 0;

        }
    }
}
