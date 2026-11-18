using Market.Domain.Entities.Tutoring;

namespace Market.Application.Modules.Tutoring.Students;

/// <summary>Grade limits per education level: elementary school 1-9, high school 1-4 (the old registration lists).</summary>
public static class StudentGradeRules
{
    public static int MaxGradeFor(EducationLevel level)
        => level == EducationLevel.HighSchool
            ? StudentEntity.Constraints.MaxHighSchoolGrade
            : StudentEntity.Constraints.MaxElementaryGrade;

    public static bool IsValidGrade(int grade, EducationLevel level)
        => grade >= StudentEntity.Constraints.MinGrade && grade <= MaxGradeFor(level);
}
