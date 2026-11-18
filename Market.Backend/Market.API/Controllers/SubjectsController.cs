using Market.Application.Modules.Subjects.Subjects.Commands.Create;
using Market.Application.Modules.Subjects.Subjects.Commands.Delete;
using Market.Application.Modules.Subjects.Subjects.Commands.Update;
using Market.Application.Modules.Subjects.Subjects.Queries.GetById;
using Market.Application.Modules.Subjects.Subjects.Queries.List;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class SubjectsController(ISender sender) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<PageResult<ListSubjectsQueryDto>> List([FromQuery] ListSubjectsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpGet("{id:int}")]
    [Authorize(Policy = AuthPolicies.Admin)]
    public async Task<GetSubjectByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        return await sender.Send(new GetSubjectByIdQuery { Id = id }, ct);
    }

    [HttpPost]
    [Authorize(Policy = AuthPolicies.Admin)]
    public async Task<ActionResult<int>> Create(CreateSubjectCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);

        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = AuthPolicies.Admin)]
    public async Task Update(int id, UpdateSubjectCommand command, CancellationToken ct)
    {
        // ID from the route takes precedence
        command.Id = id;
        await sender.Send(command, ct);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = AuthPolicies.Admin)]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteSubjectCommand { Id = id }, ct);
    }
}
