using TeledocClients.Api.Domain;

namespace TeledocClients.Api.Application;

public interface IFounderService
{
    Task<IReadOnlyList<FounderDto>> GetAllAsync(int clientId, CancellationToken ct = default);
    Task<FounderDto> GetByIdAsync(int clientId, int founderId, CancellationToken ct = default);
    Task<FounderDto> AddAsync(int clientId, FounderRequest request, CancellationToken ct = default);
    Task<FounderDto> UpdateAsync(int clientId, int founderId, FounderRequest request, CancellationToken ct = default);
    Task DeleteAsync(int clientId, int founderId, CancellationToken ct = default);
}

/// <summary>
/// Учредители являются частью агрегата «Клиент», поэтому все операции идут через корень агрегата.
/// </summary>
public class FounderService(IClientRepository clients, IUnitOfWork unitOfWork) : IFounderService
{
    public async Task<IReadOnlyList<FounderDto>> GetAllAsync(int clientId, CancellationToken ct = default) =>
        (await GetClientAsync(clientId, ct)).Founders.Select(f => f.ToDto()).ToList();

    public async Task<FounderDto> GetByIdAsync(int clientId, int founderId, CancellationToken ct = default) =>
        (await GetClientAsync(clientId, ct)).GetFounder(founderId).ToDto();

    public async Task<FounderDto> AddAsync(int clientId, FounderRequest request, CancellationToken ct = default)
    {
        var client = await GetClientAsync(clientId, ct);
        var founder = client.AddFounder(request.Inn, request.FullName);

        await unitOfWork.SaveChangesAsync(ct);   // после сохранения EF выставит Id
        return founder.ToDto();
    }

    public async Task<FounderDto> UpdateAsync(int clientId, int founderId, FounderRequest request, CancellationToken ct = default)
    {
        var client = await GetClientAsync(clientId, ct);
        client.UpdateFounder(founderId, request.Inn, request.FullName);

        await unitOfWork.SaveChangesAsync(ct);
        return client.GetFounder(founderId).ToDto();
    }

    public async Task DeleteAsync(int clientId, int founderId, CancellationToken ct = default)
    {
        var client = await GetClientAsync(clientId, ct);
        client.RemoveFounder(founderId);

        await unitOfWork.SaveChangesAsync(ct);
    }

    private async Task<Client> GetClientAsync(int clientId, CancellationToken ct) =>
        await clients.FindAsync(clientId, ct)
        ?? throw new NotFoundException($"Клиент с Id={clientId} не найден.");
}
