namespace Market.Application.Modules.Subjects.Categories.Queries.List;

public sealed class ListCategoriesQuery : BasePagedQuery<ListCategoriesQueryDto>
{
    public string? Search { get; init; }

    /// <summary>Only categories linked to this subject.</summary>
    public int? SubjectId { get; init; }
}
