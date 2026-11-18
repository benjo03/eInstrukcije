namespace Market.Application.Modules.Tutoring.Students.Queries.GetById;

/// <summary>Admin: one student with the account fields (used by the admin edit dialog).</summary>
public sealed class GetStudentByIdQuery : IRequest<GetStudentByIdQueryDto>
{
    public int Id { get; init; }
}
