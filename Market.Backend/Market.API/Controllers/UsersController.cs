using Market.Application.Modules.Identity.Users.Queries.CheckUsername;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class UsersController(ISender sender) : ControllerBase
{
    [HttpGet("check-username")]
    [AllowAnonymous]
    public async Task<CheckUsernameQueryDto> CheckUsername([FromQuery] CheckUsernameQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }
}
