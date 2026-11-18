using Market.Application.Modules.Identity.Users.Shared;

namespace Market.Application.Modules.Tutoring.Students.Commands.Register;

public sealed class RegisterStudentCommandValidator : StudentFieldsValidator<RegisterStudentCommand>
{
    public RegisterStudentCommandValidator()
    {
        UserFieldRules.UsernameRules(RuleFor(x => x.Username));
        UserFieldRules.PasswordRules(RuleFor(x => x.Password));
    }
}
