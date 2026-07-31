using FluentValidation;
using MinimalAPISample.DTOs.Request.StudentRequestDto;

namespace MinimalAPISample.Validators;

public class CreateStudentRequestValidation : AbstractValidator<CreateStudentRequest>
{
    public CreateStudentRequestValidation()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(20).WithMessage("Name must not exceed 120 characters");
        
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email address");

        RuleFor(x => x.Level)
            .NotEmpty().WithMessage("Level is required");
    }
}
