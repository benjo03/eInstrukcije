using Market.Application.Modules.Tutoring.TutorSubjects.Commands.Add;
using Market.Application.Modules.Tutoring.TutorSubjects.Commands.Remove;
using Market.Application.Modules.Tutoring.TutorSubjects.Queries.ListMy;

namespace Market.API.Controllers;

/// <summary>Subjects of the logged-in tutor. There is no tutorId anywhere: the tutor comes from the token.</summary>
[ApiController]
[Route("[controller]")]
public class TutorSubjectsController(ISender sender) : ControllerBase
{
    [HttpGet("me")]
    [Authorize(Policy = AuthPolicies.Tutor)]
    public async Task<PageResult<ListMyTutorSubjectsQueryDto>> ListMy([FromQuery] ListMyTutorSubjectsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpPost("me")]
    [Authorize(Policy = AuthPolicies.Tutor)]
    public async Task Add(AddMyTutorSubjectCommand command, CancellationToken ct)
    {
        await sender.Send(command, ct);
    }

    [HttpDelete("me/{id:int}")]
    [Authorize(Policy = AuthPolicies.Tutor)]
    public async Task Remove(int id, CancellationToken ct)
    {
        await sender.Send(new RemoveMyTutorSubjectCommand { Id = id }, ct);
    }
}
