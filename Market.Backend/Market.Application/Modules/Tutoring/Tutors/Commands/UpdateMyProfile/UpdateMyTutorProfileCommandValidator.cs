namespace Market.Application.Modules.Tutoring.Tutors.Commands.UpdateMyProfile;

public sealed class UpdateMyTutorProfileCommandValidator : TutorFieldsValidator<UpdateMyTutorProfileCommand>
{
    public UpdateMyTutorProfileCommandValidator()
    {
        UsernameRules(RuleFor(x => x.Username));
    }
}
