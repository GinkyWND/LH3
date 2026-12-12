using Microsoft.AspNetCore.Mvc;
using TeledocClients.Api.Application;

namespace TeledocClients.Api.Web.Controllers;

/// <summary>Учредители клиента. Вложенный ресурс: /api/clients/{clientId}/founders</summary>
[ApiController]
[Route("api/clients/{clientId:int}/founders")]
public class FoundersController(IFounderService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<FounderDto>>> GetAll(int clientId, CancellationToken ct = default) =>
        Ok(await service.GetAllAsync(clientId, ct));

    [HttpGet("{founderId:int}")]
    public async Task<ActionResult<FounderDto>> GetById(int clientId, int founderId, CancellationToken ct = default) =>
        Ok(await service.GetByIdAsync(clientId, founderId, ct));

    [HttpPost]
    public async Task<ActionResult<FounderDto>> Create(int clientId, [FromBody] FounderRequest request, CancellationToken ct = default)
    {
        var created = await service.AddAsync(clientId, request, ct);
        return CreatedAtAction(nameof(GetById), new { clientId, founderId = created.Id }, created);
    }

    [HttpPut("{founderId:int}")]
    public async Task<ActionResult<FounderDto>> Update(
        int clientId, int founderId, [FromBody] FounderRequest request, CancellationToken ct = default) =>
        Ok(await service.UpdateAsync(clientId, founderId, request, ct));

    [HttpDelete("{founderId:int}")]
    public async Task<IActionResult> Delete(int clientId, int founderId, CancellationToken ct = default)
    {
        await service.DeleteAsync(clientId, founderId, ct);
        return NoContent();
    }
}
