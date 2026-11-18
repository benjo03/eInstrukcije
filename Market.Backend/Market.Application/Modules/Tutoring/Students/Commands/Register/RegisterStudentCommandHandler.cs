using Market.Application.Modules.Identity.Users.Shared;
using Market.Domain.Entities.Tutoring;

namespace Market.Application.Modules.Tutoring.Students.Commands.Register;

public sealed class RegisterStudentCommandHandler(IAppDbContext ctx, IPasswordHasher<MarketUserEntity> hasher)
    : IRequestHandler<RegisterStudentCommand, int>
{
    public async Task<int> Handle(RegisterStudentCommand request, CancellationToken ct)
    {
        await UserAccountChecks.EnsureAccountIsUniqueAsync(ctx, request.Username, request.Email, null, ct);
        await UserAccountChecks.EnsureCityExistsAsync(ctx, request.CityId, ct);

        // The role is fixed here, never taken from the request (professor item 5).
        var user = new MarketUserEntity
        {
            Firstname = request.FirstName.Trim(),
            Lastname = request.LastName.Trim(),
            Username = request.Username.Trim(),
            Email = request.Email.Trim(),
            Gender = request.Gender.Trim(),
            Age = request.Age,
            PhoneNumber = request.PhoneNumber.Trim(),
            CityId = request.CityId,
            IsStudent = true,
            IsEnabled = true
        };
        user.PasswordHash = hasher.HashPassword(user, request.Password);

        // One object graph, one SaveChangesAsync: the user and the profile are created in one transaction (item 15).
        var student = new StudentEntity
        {
            User = user,
            Grade = request.Grade,
            EducationLevel = request.EducationLevel,
            PreferredMode = request.PreferredMode
        };

        ctx.Students.Add(student);
        await ctx.SaveChangesAsync(ct);

        return student.Id;
    }
}
