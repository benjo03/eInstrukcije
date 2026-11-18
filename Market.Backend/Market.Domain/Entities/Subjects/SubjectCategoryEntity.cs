using Market.Domain.Common;

namespace Market.Domain.Entities.Subjects;

/// <summary>
/// Join entity between a subject and a category.
/// It has its own Id because the template soft-deletes rows (no composite key).
/// </summary>
public class SubjectCategoryEntity : BaseEntity
{
    public int SubjectId { get; set; }
    public SubjectEntity? Subject { get; set; }

    public int CategoryId { get; set; }
    public CategoryEntity? Category { get; set; }
}
