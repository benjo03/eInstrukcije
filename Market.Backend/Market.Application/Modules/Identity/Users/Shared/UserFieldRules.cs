using System.Text.RegularExpressions;

namespace Market.Application.Modules.Identity.Users.Shared;

/// <summary>
/// Validation rules for the account fields every user has (name, email, gender, phone, username, password).
/// Used by the tutor and the student validators, so both roles follow the same rules and messages.
/// Moved from Tutoring/Tutors/TutorFieldsValidator and RegisterTutorCommandValidator (Student step, answer 4a).
/// The frontend forms use the same limits (see MIGRATION_NOTES).
/// </summary>
public static class UserFieldRules
{
    public const int NameMaxLength = MarketUserEntity.Constraints.NameMaxLength;
    public const int UsernameMinLength = 3;
    public const string UsernamePattern = "^[A-Za-z0-9._-]+$";
    public const int PasswordMinLength = 6;
    public const int PasswordMaxLength = 100;

    // 0xx xxx xxx(x) or +387 xx xxx xxx(x), spaces optional (rule taken from the old registration form).
    public static readonly Regex PhoneRegex = new(
        @"^(0\d{2}\s?\d{3}\s?\d{3,4})$|^(\+387\s?\d{2}\s?\d{3}\s?\d{3,4})$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    /// <param name="label">"First name" or "Last name"; used in the messages.</param>
    public static IRuleBuilderOptions<T, string> PersonNameRules<T>(IRuleBuilder<T, string> rule, string label)
    {
        return rule
            .NotEmpty().WithMessage($"{label} is required.")
            .MaximumLength(NameMaxLength).WithMessage($"{label} can be at most {NameMaxLength} characters long.");
    }

    public static IRuleBuilderOptions<T, string> EmailRules<T>(IRuleBuilder<T, string> rule)
    {
        return rule
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Email is not valid.")
            .MaximumLength(MarketUserEntity.Constraints.EmailMaxLength)
            .WithMessage($"Email can be at most {MarketUserEntity.Constraints.EmailMaxLength} characters long.");
    }

    public static IRuleBuilderOptions<T, string> GenderRules<T>(IRuleBuilder<T, string> rule)
    {
        return rule
            .NotEmpty().WithMessage("Gender is required.")
            .MaximumLength(MarketUserEntity.Constraints.GenderMaxLength)
            .WithMessage($"Gender can be at most {MarketUserEntity.Constraints.GenderMaxLength} characters long.");
    }

    public static IRuleBuilderOptions<T, string> PhoneNumberRules<T>(IRuleBuilder<T, string> rule)
    {
        return rule
            .NotEmpty().WithMessage("Phone number is required.")
            .MaximumLength(MarketUserEntity.Constraints.PhoneNumberMaxLength)
            .WithMessage($"Phone number can be at most {MarketUserEntity.Constraints.PhoneNumberMaxLength} characters long.")
            .Matches(PhoneRegex).WithMessage("Phone number is not in a valid format.");
    }

    /// <summary>Username rule used by register and own update (admin updates do not change the username).</summary>
    public static IRuleBuilderOptions<T, string> UsernameRules<T>(IRuleBuilder<T, string> rule)
    {
        return rule
            .NotEmpty().WithMessage("Username is required.")
            .MinimumLength(UsernameMinLength).WithMessage($"Username must be at least {UsernameMinLength} characters long.")
            .MaximumLength(MarketUserEntity.Constraints.UsernameMaxLength)
            .WithMessage($"Username can be at most {MarketUserEntity.Constraints.UsernameMaxLength} characters long.")
            .Matches(UsernamePattern).WithMessage("Username can contain only letters, digits, '.', '_' and '-'.");
    }

    /// <summary>Password rule for the register commands.</summary>
    public static IRuleBuilderOptions<T, string> PasswordRules<T>(IRuleBuilder<T, string> rule)
    {
        return rule
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(PasswordMinLength).WithMessage($"Password must be at least {PasswordMinLength} characters long.")
            .MaximumLength(PasswordMaxLength).WithMessage($"Password can be at most {PasswordMaxLength} characters long.");
    }
}
