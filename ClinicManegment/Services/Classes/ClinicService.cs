using AutoMapper;
using ClinicManagement.DTOs.Clinics;
using ClinicManagement.Entities;
using ClinicManagement.Exceptions;
using ClinicManagement.Repositories.Interfaces;
using ClinicManagement.Services.Interfaces;

namespace ClinicManagement.Services.Classes
{
    public class ClinicService : IClinicService
    {
        private readonly IGenericRepository<Clinic> _clinicRepository;
        private readonly IMapper _mapper;

        public ClinicService(IGenericRepository<Clinic> clinicRepository, IMapper mapper)
        {
            _clinicRepository = clinicRepository;
            _mapper = mapper;
        }

        public async Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDto dto, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id, ct);

            if (clinic is null) return false;

            clinic.IsActive = dto.IsActive;
            var result = await _clinicRepository.UpdateAsync(clinic, ct) > 0;
            return result;
        }

        public async Task<ClinicDto> CreateAsync(CreateClinicDto dto, CancellationToken ct = default)
        {
            if (await _clinicRepository.AnyAsync(c => c.Name == dto.Name, ct))
                throw new ConflictException($"Clinic with Name {dto.Name} already Exists");

            var clinic = _mapper.Map<Clinic>(dto);
            await _clinicRepository.AddAsync(clinic, ct);
            return _mapper.Map<ClinicDto>(clinic);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id, ct);
           
            if (clinic is null) return false;

            var result = await _clinicRepository.DeleteAsync(clinic, ct) > 0;

            return result;
        }

        public async Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default)
        {
            var clinics = await _clinicRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<ClinicDto>>(clinics);
        }

        public async Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id, ct);

            return _mapper.Map<ClinicDto>(clinic);
        }

        public async Task<bool> UpdateAsync(int id, UpdateClinicDto dto, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id, ct);

            if (clinic is null) return false;

            if (await _clinicRepository.AnyAsync(c => c.Name == dto.Name, ct))
                throw new ConflictException($"Clinic with Name {dto.Name} already Exists");

            _mapper.Map(dto, clinic);

            var result = await _clinicRepository.UpdateAsync(clinic, ct) > 0;

            return result;
        }

        public Task<bool> UpdateAsync(int id, UpdateClinicStatusDto dto, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}
