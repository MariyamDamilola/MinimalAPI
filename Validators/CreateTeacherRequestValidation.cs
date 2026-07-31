using FluentValidation;
using MinimalAPISample.DTOs.Request.StudentRequestDto;
using MinimalAPISample.DTOs.Request.TeacherRequestDto;

namespace MinimalAPISample.Validators;

public class CreateTeacherRequestValidation : AbstractValidator<CreateTeacherRequest>
{
    public CreateTeacherRequestValidation()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(20).WithMessage("Name must not exceed 120 characters");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email address");

        RuleFor(x => x.Subject)
            .NotEmpty().WithMessage("Subject is required");
    }

}
