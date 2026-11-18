namespace Market.Application.Modules.Subjects.Subjects.Queries.GetById;

public class GetSubjectByIdQuery : IRequest<GetSubjectByIdQueryDto>
{
    public int Id { get; set; }
}
