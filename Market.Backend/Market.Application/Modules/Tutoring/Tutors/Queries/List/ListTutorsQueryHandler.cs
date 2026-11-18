using System.Linq.Expressions;
using Market.Domain.Entities.Tutoring;

namespace Market.Application.Modules.Tutoring.Tutors.Queries.List;

public sealed class ListTutorsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListTutorsQuery, PageResult<ListTutorsQueryDto>>
{
    public async Task<PageResult<ListTutorsQueryDto>> Handle(ListTutorsQuery request, CancellationToken ct)
    {
        // Everything below stays an IQueryable: filtering, sorting and paging run in the database.
        var q = ctx.Tutors.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.FirstName))
        {
            var firstName = request.FirstName.Trim();
            q = q.Where(x => x.User.Firstname.Contains(firstName));
        }

        if (!string.IsNullOrWhiteSpace(request.LastName))
        {
            var lastName = request.LastName.Trim();
            q = q.Where(x => x.User.Lastname.Contains(lastName));
        }

        if (!string.IsNullOrWhiteSpace(request.Email))
        {
            var email = request.Email.Trim();
            q = q.Where(x => x.User.Email.Contains(email));
        }

        if (request.CityId is not null)
        {
            var cityId = request.CityId.Value;
            q = q.Where(x => x.User.CityId == cityId);
        }

        if (request.MinHourlyRate is not null)
        {
            var min = request.MinHourlyRate.Value;
            q = q.Where(x => x.HourlyRate >= min);
        }

        if (request.MaxHourlyRate is not null)
        {
            var max = request.MaxHourlyRate.Value;
            q = q.Where(x => x.HourlyRate <= max);
        }

        if (request.IsLiveAvailable is not null)
        {
            var live = request.IsLiveAvailable.Value;
            q = q.Where(x => x.IsLiveAvailable == live);
        }

        bool desc = request.SortDir == "desc";

        IOrderedQueryable<TutorEntity> ordered = request.SortBy switch
        {
            ListTutorsQuery.SortByFirstName => Sort(q, x => x.User.Firstname, desc),
            ListTutorsQuery.SortByCity => Sort(q, x => x.User.City!.Name, desc),
            ListTutorsQuery.SortByHourlyRate => Sort(q, x => x.HourlyRate, desc),
            ListTutorsQuery.SortByYearsOfExperience => Sort(q, x => x.YearsOfExperience, desc),
            ListTutorsQuery.SortByRating => Sort(q, x => x.Rating, desc),
            _ => Sort(q, x => x.User.Lastname, desc)
        };

        var projectedQuery = ordered
            .ThenBy(x => x.Id)
            .Select(x => new ListTutorsQueryDto
            {
                Id = x.Id,
                FirstName = x.User.Firstname,
                LastName = x.User.Lastname,
                Email = x.User.Email,
                PhoneNumber = x.User.PhoneNumber,
                Gender = x.User.Gender,
                Age = x.User.Age,
                CityId = x.User.CityId,
                CityName = x.User.City != null ? x.User.City.Name : null,
                Qualifications = x.Qualifications,
                YearsOfExperience = x.YearsOfExperience,
                Availability = x.Availability,
                Policy = x.Policy,
                HourlyRate = x.HourlyRate,
                IsLiveAvailable = x.IsLiveAvailable,
                Rating = x.Rating,
                SubjectCount = x.TutorSubjects.Select(ts => ts.SubjectId).Distinct().Count()
            });

        return await PageResult<ListTutorsQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }

    private static IOrderedQueryable<TutorEntity> Sort<TKey>(
        IQueryable<TutorEntity> q, Expression<Func<TutorEntity, TKey>> key, bool desc)
        => desc ? q.OrderByDescending(key) : q.OrderBy(key);
}
