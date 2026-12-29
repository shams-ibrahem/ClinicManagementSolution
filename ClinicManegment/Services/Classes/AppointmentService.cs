using AutoMapper;
using ClinicManagement.DTOs.Appointments;
using ClinicManagement.Entities;
using ClinicManagement.Entities.Enum;
using ClinicManagement.Exceptions;
using ClinicManagement.Repositories.Interfaces;
using ClinicManagement.Services.Interfaces;

namespace ClinicManagement.Services.Classes
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly IDoctorRepository _doctorRepository;
        private readonly IGenericRepository<Patient> _patientRepository;
        private readonly IGenericRepository<Clinic> _clinicRepository;
        private readonly IMapper _mapper;

        public AppointmentService(IAppointmentRepository appointmentRepository, IDoctorRepository doctorRepository, IGenericRepository<Patient> patientRepository,IGenericRepository<Clinic> clinicRepository, IMapper mapper)
        {
            _appointmentRepository = appointmentRepository;
            _doctorRepository = doctorRepository;
            _patientRepository = patientRepository;
            _clinicRepository = clinicRepository;
            _mapper = mapper;
        }

        public async Task<bool> CancelAsync(int id, CancellationToken ct = default)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(id, ct);

            if (appointment is null) return false;

            if (appointment.Status != AppointmentStatus.Scheduled)
                throw new ConflictException($"The Appointment is already {appointment.Status} and can't be cancelled");

            if (appointment.StartTime <= DateTime.Now)
                throw new ConflictException("The Appointment has already started and can not be cancelled");

            appointment.Status = AppointmentStatus.Cancelled;

            await _appointmentRepository.UpdateAsync(appointment, ct);

            return true;
        }

        public async Task<AppointmentDto> CreateAsync(CreateAppointmentDto dto, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetDoctorWithClinicAsync(dto.DoctorId, ct) 
                ?? throw new BadRequestException($"Doctor {dto.DoctorId} does not exists");

            if (!await _patientRepository.AnyAsync(p => p.Id == dto.PatientId, ct))
                throw new BadRequestException($"Patient {dto.PatientId} does not exists");

            var clinic = await _clinicRepository.GetByIdAsync(doctor.ClinicId, ct);

            if (clinic is null || !clinic.IsActive)
                throw new ConflictException("The doctor's clinic is inactive and cannot take new bookings");

            var end = dto.StartTime.AddMinutes(dto.DurationMinutes);

            if (await _appointmentRepository.HasPatientOverlapAsync(dto.PatientId, dto.StartTime, end, ct))
                throw new ConflictException("The patient already has a scheduled appointment during this time");

            if (await _appointmentRepository.HasDoctorOverlapAsync(dto.DoctorId, dto.StartTime, end, ct))
                throw new ConflictException("The doctor already has an appointment at this time");

            var appointment = _mapper.Map<Appointment>(dto);

            await _appointmentRepository.AddAsync(appointment, ct);

            return _mapper.Map<AppointmentDto>(await _appointmentRepository.GetByIdWithDetalis(appointment.Id, ct));
        }

        public async Task<AppointmentDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var appointments = await _appointmentRepository.GetByIdWithDetalis(id, ct);

            if (appointments is null) return null;

            return _mapper.Map<AppointmentDto>(appointments);
        }

        public async Task<IEnumerable<AppointmentDto>> SearchAsync(AppointmentQueryParameters query, CancellationToken ct = default)
        {
            var appointments = await _appointmentRepository.SearchAsync(query.DoctorId, query.Date, ct);

            return _mapper.Map<IEnumerable<AppointmentDto>>(appointments);
        }
    }
}
