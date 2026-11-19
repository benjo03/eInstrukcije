namespace Market.Application.Modules.Scheduling.Lessons.Shared;

/// <summary>Rules shared by the lesson list validators.</summary>
internal static class LessonListValidation
{
    public static IRuleBuilderOptions<T, string> MustBeLessonSortField<T>(this IRuleBuilder<T, string> rule)
        => rule.Must(v => LessonListHelper.SortFields.Contains(v))
               .WithMessage($"SortBy must be one of: {string.Join(", ", LessonListHelper.SortFields)}.");

    public static IRuleBuilderOptions<T, string> MustBeSortDirection<T>(this IRuleBuilder<T, string> rule)
        => rule.Must(v => v == "asc" || v == "desc")
               .WithMessage("SortDir must be 'asc' or 'desc'.");
}
