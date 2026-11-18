using Market.Application.Modules.Tutoring.Students.Commands.Delete;
using Market.Application.Modules.Tutoring.Students.Commands.Register;
using Market.Application.Modules.Tutoring.Students.Commands.Update;
using Market.Application.Modules.Tutoring.Students.Commands.UpdateMyProfile;
using Market.Application.Modules.Tutoring.Students.Queries.GetById;
using Market.Application.Modules.Tutoring.Students.Queries.GetMyProfile;
using Market.Application.Modules.Tutoring.Students.Queries.List;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class StudentsController(ISender sender) : ControllerBase
{
    /// <summary>Public registration. Returns the new student id only (D3); there is no token and no role in the request.</summary>
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<object>> Register(RegisterStudentCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);

        return Ok(new { id });
    }

    [HttpGet("me")]
    [Authorize(Policy = AuthPolicies.Student)]
    public async Task<GetMyStudentProfileQueryDto> GetMyProfile(CancellationToken ct)
    {
        return await sender.Send(new GetMyStudentProfileQuery(), ct);
    }

    [HttpPut("me")]
    [Authorize(Policy = AuthPolicies.Student)]
    public async Task UpdateMyProfile(UpdateMyStudentProfileCommand command, CancellationToken ct)
    {
        await sender.Send(command, ct);
    }

    [HttpGet]
    [Authorize(Policy = AuthPolicies.Admin)]
    public async Task<PageResult<ListStudentsQueryDto>> List([FromQuery] ListStudentsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpGet("{id:int}")]
    [Authorize(Policy = AuthPolicies.Admin)]
    public async Task<GetStudentByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        return await sender.Send(new GetStudentByIdQuery { Id = id }, ct);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = AuthPolicies.Admin)]
    public async Task Update(int id, UpdateStudentCommand command, CancellationToken ct)
    {
        // ID from the route takes precedence
        command.Id = id;
        await sender.Send(command, ct);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = AuthPolicies.Admin)]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteStudentCommand { Id = id }, ct);
    }
}
