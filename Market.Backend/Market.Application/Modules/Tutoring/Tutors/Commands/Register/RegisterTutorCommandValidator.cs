using Market.Application.Modules.Identity.Users.Shared;

namespace Market.Application.Modules.Tutoring.Tutors.Commands.Register;

public sealed class RegisterTutorCommandValidator : TutorFieldsValidator<RegisterTutorCommand>
{
    public RegisterTutorCommandValidator()
    {
        UserFieldRules.UsernameRules(RuleFor(x => x.Username));
        UserFieldRules.PasswordRules(RuleFor(x => x.Password));
    }
}
