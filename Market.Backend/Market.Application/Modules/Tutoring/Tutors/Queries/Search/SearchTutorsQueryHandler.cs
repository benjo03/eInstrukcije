using System.Linq.Expressions;
using Market.Domain.Entities.Tutoring;

namespace Market.Application.Modules.Tutoring.Tutors.Queries.Search;

public sealed class SearchTutorsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<SearchTutorsQuery, PageResult<SearchTutorsQueryDto>>
{
    public async Task<PageResult<SearchTutorsQueryDto>> Handle(SearchTutorsQuery request, CancellationToken ct)
    {
        // Everything below stays an IQueryable: filtering, sorting and paging run in the database.
        // Only tutors whose account is enabled are public.
        var q = ctx.Tutors.AsNoTracking().Where(x => x.User.IsEnabled);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            q = q.Where(x => x.User.Firstname.Contains(term) || x.User.Lastname.Contains(term));
        }

        if (request.SubjectId is not null && request.CategoryId is not null)
        {
            // One row must match both, not a subject on one row and a category on another.
            var subjectId = request.SubjectId.Value;
            var categoryId = request.CategoryId.Value;
            q = q.Where(x => x.TutorSubjects.Any(ts => ts.SubjectId == subjectId
                && (ts.CategoryId == categoryId
                    || (ts.CategoryId == null && ts.Subject.SubjectCategories.Any(sc => sc.CategoryId == categoryId)))));
        }
        else if (request.SubjectId is not null)
        {
            var subjectId = request.SubjectId.Value;
            q = q.Where(x => x.TutorSubjects.Any(ts => ts.SubjectId == subjectId));
        }
        else if (request.CategoryId is not null)
        {
            var categoryId = request.CategoryId.Value;
            q = q.Where(x => x.TutorSubjects.Any(ts => ts.CategoryId == categoryId
                || (ts.CategoryId == null && ts.Subject.SubjectCategories.Any(sc => sc.CategoryId == categoryId))));
        }

        if (request.MinPrice is not null)
        {
            var min = request.MinPrice.Value;
            q = q.Where(x => x.HourlyRate >= min);
        }

        if (request.MaxPrice is not null)
        {
            var max = request.MaxPrice.Value;
            q = q.Where(x => x.HourlyRate <= max);
        }

        if (request.CityId is not null)
        {
            var cityId = request.CityId.Value;
            q = q.Where(x => x.User.CityId == cityId);
        }

        if (request.InPersonAvailable is true)
            q = q.Where(x => x.IsLiveAvailable);

        bool desc = request.SortDir == "desc";

        IOrderedQueryable<TutorEntity> ordered = request.SortBy switch
        {
            SearchTutorsQuery.SortByHourlyRate => Sort(q, x => x.HourlyRate, desc),
            SearchTutorsQuery.SortByYearsOfExperience => Sort(q, x => x.YearsOfExperience, desc),
            SearchTutorsQuery.SortByName => desc
                ? q.OrderByDescending(x => x.User.Firstname).ThenByDescending(x => x.User.Lastname)
                : q.OrderBy(x => x.User.Firstname).ThenBy(x => x.User.Lastname),
            _ => Sort(q, x => x.Rating, desc)
        };

        var projectedQuery = ordered
            .ThenBy(x => x.Id)
            .Select(x => new SearchTutorsQueryDto
            {
                Id = x.Id,
                FirstName = x.User.Firstname,
                LastName = x.User.Lastname,
                CityName = x.User.City != null ? x.User.City.Name : null,
                ProfileImageUrl = x.User.ProfileImageUrl,
                Qualifications = x.Qualifications,
                YearsOfExperience = x.YearsOfExperience,
                HourlyRate = x.HourlyRate,
                IsLiveAvailable = x.IsLiveAvailable,
                Rating = x.Rating,
                // Distinct subjects (a tutor can have several category rows for one subject).
                Subjects = ctx.Subjects
                    .Where(s => s.TutorSubjects.Any(ts => ts.TutorId == x.Id))
                    .OrderBy(s => s.Name)
                    .ThenBy(s => s.DifficultyLevel)
                    .Select(s => new SearchTutorsSubjectDto
                    {
                        Id = s.Id,
                        Name = s.Name,
                        DifficultyLevel = s.DifficultyLevel
                    })
                    .ToList()
            });

        return await PageResult<SearchTutorsQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }

    private static IOrderedQueryable<TutorEntity> Sort<TKey>(
        IQueryable<TutorEntity> q, Expression<Func<TutorEntity, TKey>> key, bool desc)
        => desc ? q.OrderByDescending(key) : q.OrderBy(key);
}
