using ClinicManagement.DTOs.Doctors;
using ClinicManagement.DTOs.Patients;
using ClinicManagement.Entities;
using ClinicManagement.Exceptions;
using ClinicManagement.Services.Classes;
using ClinicManagement.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Controllers
{
    public class DoctorsController : ApiBaseController
    {
        private readonly IDoctorService _doctorService;
        private readonly IValidator<CreateDoctorDto> _createValidator;
        private readonly IValidator<UpdateDoctorDto> _updateValidator;

        public DoctorsController(IDoctorService doctorService, IValidator<CreateDoctorDto> createValidator, IValidator<UpdateDoctorDto> updateValidator)
        {
            _doctorService = doctorService;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAll([FromQuery] int? clinicId, CancellationToken ct)
        {
            return Ok(await _doctorService.GetAllAsync(clinicId,ct));
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DoctorDto>> GetById(int id, CancellationToken ct)
        {
            var doctor = await _doctorService.GetByIdAsync(id, ct);

            return doctor is null ? NotFound() : Ok(doctor);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<DoctorDto>> Create(CreateDoctorDto dto, CancellationToken ct)
        {
            var result = await _createValidator.ValidateAsync(dto, ct);

            if (!result.IsValid)
                return ValidationProblem(ToModelState(result));

            var doctor = await _doctorService.CreateAsync(dto, ct);
            
            if (doctor is null) return NotFound();
            
            return CreatedAtAction(nameof(GetById), new { id = doctor.Id }, doctor);

        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(int id, UpdateDoctorDto dto, CancellationToken ct)
        {
            var result = await _updateValidator.ValidateAsync(dto, ct);

            if (!result.IsValid)
                return ValidationProblem(ToModelState(result));

            return await _doctorService.UpdateAsync(id, dto, ct) ? NoContent() : NotFound();
        
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            return await _doctorService.DeleteAsync(id, ct) ? NoContent() : NotFound();
        }
    }
}
