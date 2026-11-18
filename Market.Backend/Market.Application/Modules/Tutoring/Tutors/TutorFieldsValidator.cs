using Market.Application.Modules.Identity.Users.Shared;
using Market.Domain.Entities.Tutoring;

namespace Market.Application.Modules.Tutoring.Tutors;

/// <summary>
/// Single place for the rules the three tutor commands share.
/// The account rules (name, email, gender, phone, username) come from <see cref="UserFieldRules"/>,
/// shared with the student commands. The frontend forms use the same limits (see MIGRATION_NOTES, Tutor frontend).
/// </summary>
public abstract class TutorFieldsValidator<T> : AbstractValidator<T> where T : ITutorFields
{
    protected TutorFieldsValidator()
    {
        UserFieldRules.PersonNameRules(RuleFor(x => x.FirstName), "First name");
        UserFieldRules.PersonNameRules(RuleFor(x => x.LastName), "Last name");
        UserFieldRules.EmailRules(RuleFor(x => x.Email));
        UserFieldRules.GenderRules(RuleFor(x => x.Gender));

        RuleFor(x => x.Age)
            .InclusiveBetween(TutorEntity.Constraints.MinAge, TutorEntity.Constraints.MaxAge)
            .WithMessage($"Age must be between {TutorEntity.Constraints.MinAge} and {TutorEntity.Constraints.MaxAge}.");

        UserFieldRules.PhoneNumberRules(RuleFor(x => x.PhoneNumber));

        RuleFor(x => x.CityId)
            .GreaterThan(0).WithMessage("City is required.");

        RuleFor(x => x.Qualifications)
            .NotEmpty().WithMessage("Qualifications are required.")
            .MaximumLength(TutorEntity.Constraints.QualificationsMaxLength)
            .WithMessage($"Qualifications can be at most {TutorEntity.Constraints.QualificationsMaxLength} characters long.");

        RuleFor(x => x.YearsOfExperience)
            .InclusiveBetween(0, TutorEntity.Constraints.MaxYearsOfExperience)
            .WithMessage($"Years of experience must be between 0 and {TutorEntity.Constraints.MaxYearsOfExperience}.");

        RuleFor(x => x.Availability)
            .NotEmpty().WithMessage("Availability is required.")
            .MaximumLength(TutorEntity.Constraints.AvailabilityMaxLength)
            .WithMessage($"Availability can be at most {TutorEntity.Constraints.AvailabilityMaxLength} characters long.");

        RuleFor(x => x.Policy)
            .NotEmpty().WithMessage("Cancellation policy is required.")
            .MaximumLength(TutorEntity.Constraints.PolicyMaxLength)
            .WithMessage($"Cancellation policy can be at most {TutorEntity.Constraints.PolicyMaxLength} characters long.");

        RuleFor(x => x.HourlyRate)
            .InclusiveBetween(TutorEntity.Constraints.MinHourlyRate, TutorEntity.Constraints.MaxHourlyRate)
            .WithMessage($"Hourly rate must be between {TutorEntity.Constraints.MinHourlyRate} and {TutorEntity.Constraints.MaxHourlyRate}.")
            .PrecisionScale(10, 2, false).WithMessage("Hourly rate can have at most 2 decimal places.");
    }
}
