using Market.Application.Modules.Fakture.Commands.Create;
using Market.Application.Modules.Fakture.Commands.Update;
using Market.Application.Modules.Fakture.Queries.GetById;
using Market.Application.Modules.Fakture.Queries.List;
using Market.Application.Modules.Sales.Orders.Commands.Create;
using Market.Application.Modules.Sales.Orders.Commands.Update;
using Market.Application.Modules.Sales.Orders.Queries.GetById;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class FaktureController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<PageResult<ListFaktureQueryDto>> List([FromQuery] ListFaktureQuery query, CancellationToken ct)
    {
        var result = await sender.Send(query, ct);
        return result;
    }
    [HttpPost]
    // Fallback policy already requires authenticated user
    public async Task<ActionResult<int>> Create(CreateFakturaCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);

        return Ok(new {id});
    }
    [HttpPut("{id:int}")]
    public async Task Update(int id, UpdateFakturaCommand command, CancellationToken ct)
    {
        // ID from the route takes precedence
        command.Id = id;
        await sender.Send(command, ct);
        // no return -> 204 No Content
    }
    [HttpGet("{id:int}")]
    public async Task<GetFakturaByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        var dto = await sender.Send(new GetFakturaByIdQuery { Id = id }, ct);
        return dto; // if NotFoundException -> 404 via middleware
    }
}
