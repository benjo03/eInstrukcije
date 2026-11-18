using System.Linq.Expressions;
using Market.Domain.Entities.Tutoring;

namespace Market.Application.Modules.Tutoring.Students.Queries.List;

public sealed class ListStudentsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListStudentsQuery, PageResult<ListStudentsQueryDto>>
{
    public async Task<PageResult<ListStudentsQueryDto>> Handle(ListStudentsQuery request, CancellationToken ct)
    {
        // Everything below stays an IQueryable: filtering, sorting and paging run in the database.
        var q = ctx.Students.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            q = q.Where(x => x.User.Firstname.Contains(search)
                             || x.User.Lastname.Contains(search)
                             || x.User.Email.Contains(search)
                             || x.User.Username.Contains(search));
        }

        if (request.Grade is not null)
        {
            var grade = request.Grade.Value;
            q = q.Where(x => x.Grade == grade);
        }

        if (request.EducationLevel is not null)
        {
            var level = request.EducationLevel.Value;
            q = q.Where(x => x.EducationLevel == level);
        }

        if (request.CityId is not null)
        {
            var cityId = request.CityId.Value;
            q = q.Where(x => x.User.CityId == cityId);
        }

        if (request.PreferredMode is not null)
        {
            var mode = request.PreferredMode.Value;
            q = q.Where(x => x.PreferredMode == mode);
        }

        bool desc = request.SortDir == "desc";

        IOrderedQueryable<StudentEntity> ordered = request.SortBy switch
        {
            ListStudentsQuery.SortByFirstName => Sort(q, x => x.User.Firstname, desc),
            ListStudentsQuery.SortByEmail => Sort(q, x => x.User.Email, desc),
            ListStudentsQuery.SortByCity => Sort(q, x => x.User.City!.Name, desc),
            ListStudentsQuery.SortByEducationLevel => Sort(q, x => x.EducationLevel, desc),
            ListStudentsQuery.SortByGrade => Sort(q, x => x.Grade, desc),
            _ => Sort(q, x => x.User.Lastname, desc)
        };

        var projectedQuery = ordered
            .ThenBy(x => x.Id)
            .Select(x => new ListStudentsQueryDto
            {
                Id = x.Id,
                Username = x.User.Username,
                FirstName = x.User.Firstname,
                LastName = x.User.Lastname,
                Email = x.User.Email,
                PhoneNumber = x.User.PhoneNumber,
                Gender = x.User.Gender,
                Age = x.User.Age,
                CityId = x.User.CityId,
                CityName = x.User.City != null ? x.User.City.Name : null,
                Grade = x.Grade,
                EducationLevel = x.EducationLevel,
                PreferredMode = x.PreferredMode
            });

        return await PageResult<ListStudentsQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }

    private static IOrderedQueryable<StudentEntity> Sort<TKey>(
        IQueryable<StudentEntity> q, Expression<Func<StudentEntity, TKey>> key, bool desc)
        => desc ? q.OrderByDescending(key) : q.OrderBy(key);
}
