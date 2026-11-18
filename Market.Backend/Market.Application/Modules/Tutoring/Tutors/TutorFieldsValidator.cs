using System.Text.RegularExpressions;
using Market.Domain.Entities.Tutoring;

namespace Market.Application.Modules.Tutoring.Tutors;

/// <summary>
/// Single place for the rules the three tutor commands share.
/// The frontend forms use the same limits (see MIGRATION_NOTES, Tutor frontend).
/// </summary>
public abstract class TutorFieldsValidator<T> : AbstractValidator<T> where T : ITutorFields
{
    public const int NameMaxLength = 100;
    public const string UsernamePattern = "^[A-Za-z0-9._-]+$";

    // 0xx xxx xxx(x) or +387 xx xxx xxx(x), spaces optional (rule taken from the old registration form).
    public static readonly Regex PhoneRegex = new(
        @"^(0\d{2}\s?\d{3}\s?\d{3,4})$|^(\+387\s?\d{2}\s?\d{3}\s?\d{3,4})$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    protected TutorFieldsValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(NameMaxLength).WithMessage($"First name can be at most {NameMaxLength} characters long.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(NameMaxLength).WithMessage($"Last name can be at most {NameMaxLength} characters long.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Email is not valid.")
            .MaximumLength(MarketUserEntity.Constraints.EmailMaxLength)
            .WithMessage($"Email can be at most {MarketUserEntity.Constraints.EmailMaxLength} characters long.");

        RuleFor(x => x.Gender)
            .NotEmpty().WithMessage("Gender is required.")
            .MaximumLength(MarketUserEntity.Constraints.GenderMaxLength)
            .WithMessage($"Gender can be at most {MarketUserEntity.Constraints.GenderMaxLength} characters long.");

        RuleFor(x => x.Age)
            .InclusiveBetween(TutorEntity.Constraints.MinAge, TutorEntity.Constraints.MaxAge)
            .WithMessage($"Age must be between {TutorEntity.Constraints.MinAge} and {TutorEntity.Constraints.MaxAge}.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.")
            .MaximumLength(MarketUserEntity.Constraints.PhoneNumberMaxLength)
            .WithMessage($"Phone number can be at most {MarketUserEntity.Constraints.PhoneNumberMaxLength} characters long.")
            .Matches(PhoneRegex).WithMessage("Phone number is not in a valid format.");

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

    /// <summary>Username rule used by register and own update (admin update does not change the username).</summary>
    protected static IRuleBuilderOptions<TCommand, string> UsernameRules<TCommand>(IRuleBuilder<TCommand, string> rule)
    {
        return rule
            .NotEmpty().WithMessage("Username is required.")
            .MinimumLength(3).WithMessage("Username must be at least 3 characters long.")
            .MaximumLength(MarketUserEntity.Constraints.UsernameMaxLength)
            .WithMessage($"Username can be at most {MarketUserEntity.Constraints.UsernameMaxLength} characters long.")
            .Matches(UsernamePattern).WithMessage("Username can contain only letters, digits, '.', '_' and '-'.");
    }
}
