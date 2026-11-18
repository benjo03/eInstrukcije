using Market.Application.Modules.Tutoring.Tutors.Commands.Delete;
using Market.Application.Modules.Tutoring.Tutors.Commands.Register;
using Market.Application.Modules.Tutoring.Tutors.Commands.Update;
using Market.Application.Modules.Tutoring.Tutors.Commands.UpdateMyProfile;
using Market.Application.Modules.Tutoring.Tutors.Queries.GetMyProfile;
using Market.Application.Modules.Tutoring.Tutors.Queries.GetPublicProfile;
using Market.Application.Modules.Tutoring.Tutors.Queries.List;
using Market.Application.Modules.Tutoring.Tutors.Queries.Search;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class TutorsController(ISender sender) : ControllerBase
{
    /// <summary>Public registration. Returns the new tutor id only (D3); there is no token and no role in the request.</summary>
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<object>> Register(RegisterTutorCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);

        return Ok(new { id });
    }

    [HttpGet("search")]
    [AllowAnonymous]
    public async Task<PageResult<SearchTutorsQueryDto>> Search([FromQuery] SearchTutorsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpGet("{id:int}/public")]
    [AllowAnonymous]
    public async Task<GetTutorPublicProfileQueryDto> GetPublicProfile(int id, CancellationToken ct)
    {
        return await sender.Send(new GetTutorPublicProfileQuery { Id = id }, ct);
    }

    [HttpGet("me")]
    [Authorize(Policy = AuthPolicies.Tutor)]
    public async Task<GetMyTutorProfileQueryDto> GetMyProfile(CancellationToken ct)
    {
        return await sender.Send(new GetMyTutorProfileQuery(), ct);
    }

    [HttpPut("me")]
    [Authorize(Policy = AuthPolicies.Tutor)]
    public async Task UpdateMyProfile(UpdateMyTutorProfileCommand command, CancellationToken ct)
    {
        await sender.Send(command, ct);
    }

    [HttpGet]
    [Authorize(Policy = AuthPolicies.Admin)]
    public async Task<PageResult<ListTutorsQueryDto>> List([FromQuery] ListTutorsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = AuthPolicies.Admin)]
    public async Task Update(int id, UpdateTutorCommand command, CancellationToken ct)
    {
        // ID from the route takes precedence
        command.Id = id;
        await sender.Send(command, ct);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = AuthPolicies.Admin)]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteTutorCommand { Id = id }, ct);
    }
}
