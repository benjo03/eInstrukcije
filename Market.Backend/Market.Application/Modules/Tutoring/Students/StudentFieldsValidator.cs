using Market.Application.Modules.Identity.Users.Shared;
using Market.Domain.Entities.Tutoring;

namespace Market.Application.Modules.Tutoring.Students;

/// <summary>
/// Single place for the rules the three student commands share.
/// Account rules come from <see cref="UserFieldRules"/> (same as the tutor commands).
/// </summary>
public abstract class StudentFieldsValidator<T> : AbstractValidator<T> where T : IStudentFields
{
    protected StudentFieldsValidator()
    {
        UserFieldRules.PersonNameRules(RuleFor(x => x.FirstName), "First name");
        UserFieldRules.PersonNameRules(RuleFor(x => x.LastName), "Last name");
        UserFieldRules.EmailRules(RuleFor(x => x.Email));
        UserFieldRules.GenderRules(RuleFor(x => x.Gender));

        RuleFor(x => x.Age)
            .InclusiveBetween(StudentEntity.Constraints.MinAge, StudentEntity.Constraints.MaxAge)
            .WithMessage($"Age must be between {StudentEntity.Constraints.MinAge} and {StudentEntity.Constraints.MaxAge}.");

        UserFieldRules.PhoneNumberRules(RuleFor(x => x.PhoneNumber));

        RuleFor(x => x.CityId)
            .GreaterThan(0).WithMessage("City is required.");

        RuleFor(x => x.EducationLevel)
            .IsInEnum().WithMessage("Education level is not valid.");

        RuleFor(x => x.PreferredMode)
            .IsInEnum().WithMessage("Preferred mode is not valid.");

        RuleFor(x => x.Grade)
            .Must((cmd, grade) => StudentGradeRules.IsValidGrade(grade, cmd.EducationLevel))
            .When(x => Enum.IsDefined(x.EducationLevel))
            .WithMessage(x => $"Grade must be between {StudentEntity.Constraints.MinGrade} and {StudentGradeRules.MaxGradeFor(x.EducationLevel)} for this education level.");
    }
}
