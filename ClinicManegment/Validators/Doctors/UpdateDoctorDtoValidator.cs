using ClinicManagement.DTOs.Doctors;
using FluentValidation;

namespace ClinicManagement.Validators.Doctors
{
    public class UpdateDoctorDtoValidator : AbstractValidator<UpdateDoctorDto>
    {
        public UpdateDoctorDtoValidator()
        {
            RuleFor(d => d.FullName)
                .NotEmpty()
                .Length(3, 100);

            RuleFor(d => d.Phone)
                .NotEmpty()
                .Matches(@"^(010|011|012|015)\d{8}$")
                .WithMessage("Enter a valid Egyptian Mobile Number");

            RuleFor(d => d.Email)
                .EmailAddress()
                .MaximumLength(100)
                .When(d => !string.IsNullOrWhiteSpace(d.Email));
        }
    }
}
