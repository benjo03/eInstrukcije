using Market.Application.Modules.Identity.Users.Shared;

namespace Market.Application.Modules.Tutoring.Tutors.Commands.UpdateMyProfile;

public sealed class UpdateMyTutorProfileCommandValidator : TutorFieldsValidator<UpdateMyTutorProfileCommand>
{
    public UpdateMyTutorProfileCommandValidator()
    {
        UserFieldRules.UsernameRules(RuleFor(x => x.Username));
    }
}
