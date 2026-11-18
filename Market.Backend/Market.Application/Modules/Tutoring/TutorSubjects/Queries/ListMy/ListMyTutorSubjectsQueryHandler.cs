using System.Linq.Expressions;
using Market.Domain.Entities.Tutoring;

namespace Market.Application.Modules.Tutoring.TutorSubjects.Queries.ListMy;

public sealed class ListMyTutorSubjectsQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ListMyTutorSubjectsQuery, PageResult<ListMyTutorSubjectsQueryDto>>
{
    public async Task<PageResult<ListMyTutorSubjectsQueryDto>> Handle(ListMyTutorSubjectsQuery request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketForbiddenException("User is not authenticated.");

        // The caller's own rows only; the tutor is found through the token's user id in the same query.
        var q = ctx.TutorSubjects.AsNoTracking().Where(x => x.Tutor.UserId == userId);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            q = q.Where(x => x.Subject.Name.Contains(term));
        }

        if (request.SubjectId is not null)
        {
            var subjectId = request.SubjectId.Value;
            q = q.Where(x => x.SubjectId == subjectId);
        }

        if (request.CategoryId is not null)
        {
            var categoryId = request.CategoryId.Value;
            q = q.Where(x => x.CategoryId == categoryId);
        }

        bool desc = request.SortDir == "desc";

        IOrderedQueryable<TutorSubjectEntity> ordered = request.SortBy switch
        {
            ListMyTutorSubjectsQuery.SortByDifficultyLevel => Sort(q, x => x.Subject.DifficultyLevel, desc),
            ListMyTutorSubjectsQuery.SortByCategoryName => Sort(q, x => x.Category!.Name, desc),
            _ => Sort(q, x => x.Subject.Name, desc)
        };

        var projectedQuery = ordered
            .ThenBy(x => x.Id)
            .Select(x => new ListMyTutorSubjectsQueryDto
            {
                Id = x.Id,
                SubjectId = x.SubjectId,
                SubjectName = x.Subject.Name,
                DifficultyLevel = x.Subject.DifficultyLevel,
                CategoryId = x.CategoryId,
                CategoryName = x.Category != null ? x.Category.Name : null
            });

        return await PageResult<ListMyTutorSubjectsQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }

    private static IOrderedQueryable<TutorSubjectEntity> Sort<TKey>(
        IQueryable<TutorSubjectEntity> q, Expression<Func<TutorSubjectEntity, TKey>> key, bool desc)
        => desc ? q.OrderByDescending(key) : q.OrderBy(key);
}
