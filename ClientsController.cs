using Microsoft.AspNetCore.Mvc;
using TeledocClients.Api.Application;
using TeledocClients.Api.Domain;

namespace TeledocClients.Api.Web.Controllers;

[ApiController]
[Route("api/clients")]
public class ClientsController(IClientService service) : ControllerBase
{
    /// <summary>Список клиентов. Фильтр: ?type=LegalEntity|SoleProprietor, пагинация: ?page=1&amp;pageSize=20</summary>
    [HttpGet]
    public async Task<ActionResult<PagedResult<ClientSummaryDto>>> GetAll(
        [FromQuery] ClientType? type,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default) =>
        Ok(await service.GetAllAsync(type, page, pageSize, ct));

    /// <summary>Клиент по Id вместе с учредителями.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClientDto>> GetById(int id, CancellationToken ct = default) =>
        Ok(await service.GetByIdAsync(id, ct));

    /// <summary>Создание клиента. Возвращает 201 и заголовок Location.</summary>
    [HttpPost]
    public async Task<ActionResult<ClientDto>> Create([FromBody] ClientRequest request, CancellationToken ct = default)
    {
        var created = await service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Полное обновление клиента.</summary>
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ClientDto>> Update(int id, [FromBody] ClientRequest request, CancellationToken ct = default) =>
        Ok(await service.UpdateAsync(id, request, ct));

    /// <summary>Удаление клиента вместе с учредителями.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
    {
        await service.DeleteAsync(id, ct);
        return NoContent();
    }
}
