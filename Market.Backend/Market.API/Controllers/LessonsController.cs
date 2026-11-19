using Market.Application.Modules.Scheduling.Lessons.Commands.Cancel;
using Market.Application.Modules.Scheduling.Lessons.Commands.Create;
using Market.Application.Modules.Scheduling.Lessons.Commands.UpdateStatus;
using Market.Application.Modules.Scheduling.Lessons.Queries.List;
using Market.Application.Modules.Scheduling.Lessons.Queries.ListMy;
using Market.Application.Modules.Scheduling.Lessons.Queries.ListTutorBusySlots;
using Market.Application.Modules.Scheduling.Lessons.Shared;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class LessonsController(ISender sender) : ControllerBase
{
    /// <summary>Admin list of all lessons (filters, sorting and paging in the database).</summary>
    [HttpGet]
    [Authorize(Policy = AuthPolicies.Admin)]
    public async Task<PageResult<LessonListItemDto>> List([FromQuery] ListLessonsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    /// <summary>The logged-in tutor's or student's own lessons. The role comes from the token; the handler rejects admins.</summary>
    [HttpGet("me")]
    [Authorize]
    public async Task<PageResult<LessonListItemDto>> ListMy([FromQuery] ListMyLessonsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    /// <summary>Booked time ranges of a tutor (times only, no names) for the booking calendar.</summary>
    [HttpGet("tutor/{tutorId:int}/busy-slots")]
    [Authorize]
    public async Task<PageResult<ListTutorBusySlotsQueryDto>> ListTutorBusySlots(
        int tutorId, [FromQuery] ListTutorBusySlotsQuery query, CancellationToken ct)
    {
        // The route id takes precedence over a query-string value.
        return await sender.Send(new ListTutorBusySlotsQuery
        {
            TutorId = tutorId,
            From = query.From,
            To = query.To,
            Paging = query.Paging
        }, ct);
    }

    /// <summary>A student books a lesson. The student is the logged-in user. Returns the new lesson id.</summary>
    [HttpPost]
    [Authorize(Policy = AuthPolicies.Student)]
    public async Task<ActionResult<object>> Create(CreateLessonCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);

        return Ok(new { id });
    }

    /// <summary>Cancels a scheduled lesson that has not started. Tutor or student of the lesson, or an admin (checked in the handler).</summary>
    [HttpPut("{id:int}/cancel")]
    [Authorize]
    public async Task Cancel(int id, CancellationToken ct)
    {
        await sender.Send(new CancelLessonCommand { Id = id }, ct);
    }

    /// <summary>The tutor of the lesson (or an admin) marks a finished scheduled lesson as Held or Missed.</summary>
    [HttpPut("{id:int}/status")]
    [Authorize]
    public async Task UpdateStatus(int id, UpdateLessonStatusCommand command, CancellationToken ct)
    {
        // ID from the route takes precedence
        command.Id = id;
        await sender.Send(command, ct);
    }
}
