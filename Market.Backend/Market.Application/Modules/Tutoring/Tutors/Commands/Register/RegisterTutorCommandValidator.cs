namespace Market.Application.Modules.Tutoring.Tutors.Commands.Register;

public sealed class RegisterTutorCommandValidator : TutorFieldsValidator<RegisterTutorCommand>
{
    public const int PasswordMinLength = 6;
    public const int PasswordMaxLength = 100;

    public RegisterTutorCommandValidator()
    {
        UsernameRules(RuleFor(x => x.Username));

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(PasswordMinLength).WithMessage($"Password must be at least {PasswordMinLength} characters long.")
            .MaximumLength(PasswordMaxLength).WithMessage($"Password can be at most {PasswordMaxLength} characters long.");
    }
}
