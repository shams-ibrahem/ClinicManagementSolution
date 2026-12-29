using ClinicManagement.Entities;

namespace ClinicManagement.Repositories.Interfaces
{
    public interface IAppointmentRepository:IGenericRepository<Appointment>
    {
        Task<bool> HasDoctorOverlapAsync(int doctorId, DateTime start, DateTime end, CancellationToken ct = default);
        Task<bool> HasPatientOverlapAsync(int patientId, DateTime start, DateTime end, CancellationToken ct = default);
        Task<bool> HasUpcomingAppointmentForDoctorAsync(int doctorId, DateTime from, CancellationToken ct = default);
        Task<IEnumerable<Appointment>> GetPatientAppointmentsAsync(int patientId, CancellationToken ct = default);
        Task<IEnumerable<Appointment>> SearchAsync(int? doctorId, DateOnly? date, CancellationToken ct = default);
        Task<Appointment?> GetByIdWithDetalis(int id, CancellationToken ct = default);
    }
}
