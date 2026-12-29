using ClinicManagement.Entities;

namespace ClinicManagement.Repositories.Interfaces
{
    public interface IDoctorRepository : IGenericRepository<Doctor>
    {
        Task<Doctor?> GetDoctorWithClinicAsync(int id, CancellationToken ct = default);
    }
}
