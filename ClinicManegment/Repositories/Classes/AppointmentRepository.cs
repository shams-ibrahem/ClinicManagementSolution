using ClinicManagement.Contexts;
using ClinicManagement.Entities;
using ClinicManagement.Entities.Enum;
using ClinicManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ClinicManagement.Repositories.Classes
{
    public class AppointmentRepository : GenericRepository<Appointment>,IAppointmentRepository
    {
        public AppointmentRepository(ClinicDbContext dbContext):base(dbContext)
        {
            
        }

        public Task<Appointment?> GetByIdWithDetalis(int id, CancellationToken ct = default)
        {
            return _set.Include(a => a.Patient).Include(a => a.Doctor).ThenInclude(d => d.Clinic).FirstOrDefaultAsync(a => a.Id == id, ct);
        }

        public async Task<IEnumerable<Appointment>> GetPatientAppointmentsAsync(int patientId, CancellationToken ct = default)
        {
            return await _set.Include(a =>a.Patient).Include(a=>a.Doctor).ThenInclude(d=>d.Clinic)
                .Where(a=>a.PatientId == patientId)
                .OrderByDescending(a=>a.StartTime)
                .AsNoTracking().ToListAsync();
        }

        public Task<bool> HasDoctorOverlapAsync(int doctorId, DateTime start, DateTime end, CancellationToken ct = default)
        {
            return _set.AnyAsync(a => a.DoctorId == doctorId && a.Status == AppointmentStatus.Scheduled && a.StartTime < end && start < a.EndTime);
        }

        public Task<bool> HasPatientOverlapAsync(int patientId, DateTime start, DateTime end, CancellationToken ct = default)
        {
            return _set.AnyAsync(a => a.PatientId == patientId && a.Status == AppointmentStatus.Scheduled && a.StartTime < end && start < a.EndTime);
        }

        public Task<bool> HasUpcomingAppointmentForDoctorAsync(int doctorId, DateTime from, CancellationToken ct = default)
        {
            return _set.AnyAsync(a => a.DoctorId == doctorId && a.Status == AppointmentStatus.Scheduled && a.StartTime > from);
        }

        public async Task<IEnumerable<Appointment>> SearchAsync(int? doctorId, DateOnly? date, CancellationToken ct = default)
        {
            var query = _set.Include(a => a.Patient).Include(a => a.Doctor).ThenInclude(d => d.Clinic).AsNoTracking();

            if (doctorId is not null)
                query = query.Where(a => a.DoctorId == doctorId);

            if(date is not null)
            {
                var from = date.Value.ToDateTime(TimeOnly.MinValue);
                var to = from.AddDays(1);//24h

                query = query.Where(a => a.StartTime >= from && a.StartTime < to);
            }

            return await query.OrderBy(a => a.StartTime).ToListAsync();
        }
    }
}
