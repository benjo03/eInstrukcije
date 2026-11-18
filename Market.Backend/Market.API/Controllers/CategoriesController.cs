using Market.Application.Modules.Subjects.Categories.Queries.List;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class CategoriesController(ISender sender) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<PageResult<ListCategoriesQueryDto>> List([FromQuery] ListCategoriesQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }
}
