using Market.Domain.Common;

namespace Market.Domain.Entities.Subjects;

/// <summary>
/// Represents a topic (category) within one or more subjects, e.g. "Algebra".
/// </summary>
public class CategoryEntity : BaseEntity
{
    /// <summary>
    /// Name of the category.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Subjects this category is linked to. Read-only: changes are made through <see cref="SubjectCategoryEntity"/>.
    /// </summary>
    public IReadOnlyCollection<SubjectCategoryEntity> SubjectCategories { get; private set; } = new List<SubjectCategoryEntity>();

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        public const int NameMaxLength = 100;
    }
}
