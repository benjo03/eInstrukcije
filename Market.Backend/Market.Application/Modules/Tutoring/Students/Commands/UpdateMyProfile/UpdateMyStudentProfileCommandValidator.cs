using Market.Application.Modules.Identity.Users.Shared;

namespace Market.Application.Modules.Tutoring.Students.Commands.UpdateMyProfile;

public sealed class UpdateMyStudentProfileCommandValidator : StudentFieldsValidator<UpdateMyStudentProfileCommand>
{
    public UpdateMyStudentProfileCommandValidator()
    {
        UserFieldRules.UsernameRules(RuleFor(x => x.Username));
    }
}
