using ClinicManagement.DTOs.Clinics;
using ClinicManagement.DTOs.Patients;
using FluentValidation;

namespace ClinicManagement.Validators.Patients
{
    public class CreatePatientDtoValidator : AbstractValidator<CreatePatientDto>
    {
        // why we write validation rules inside ctor
        // aps.Net core -> create instance -> execute logic inside the ctor
        public CreatePatientDtoValidator()
        {
            // fluent interface pattern [like builder design pattern]

            RuleFor(p => p.FullName).NotEmpty().Length(3, 100);

            RuleFor(p => p.Phone).NotEmpty().Matches(@"^(010|011|012|015)\d{8}$")
                .WithMessage("Enter A Valid Egyptian Phone Number");

            RuleFor(p => p.Email).EmailAddress().MaximumLength(100)
                .When(p => !string.IsNullOrEmpty(p.Email));

            RuleFor(p => p.DateOfBirth).LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.Now));

            RuleFor(p => p.Gender).IsInEnum();
        }
    }
}
