using TeledocClients.Api.Domain;

namespace TeledocClients.Api.Application;

public interface IClientService
{
    Task<PagedResult<ClientSummaryDto>> GetAllAsync(ClientType? type, int page, int pageSize, CancellationToken ct = default);
    Task<ClientDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ClientDto> CreateAsync(ClientRequest request, CancellationToken ct = default);
    Task<ClientDto> UpdateAsync(int id, ClientRequest request, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}

/// <summary>Сценарии работы с клиентами: координирует репозиторий, домен и UnitOfWork.</summary>
public class ClientService(IClientRepository clients, IUnitOfWork unitOfWork) : IClientService
{
    private const int MaxPageSize = 100;

    public async Task<PagedResult<ClientSummaryDto>> GetAllAsync(
        ClientType? type, int page, int pageSize, CancellationToken ct = default)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        var (items, total) = await clients.SearchAsync(type, (page - 1) * pageSize, pageSize, ct);

        return new PagedResult<ClientSummaryDto>(
            items.Select(c => c.ToSummaryDto()).ToList(), page, pageSize, total);
    }

    public async Task<ClientDto> GetByIdAsync(int id, CancellationToken ct = default) =>
        (await GetExistingAsync(id, ct)).ToDto();

    public async Task<ClientDto> CreateAsync(ClientRequest request, CancellationToken ct = default)
    {
        // Сначала доменная валидация (создание сущности), затем проверка уникальности
        var client = new Client(request.Inn, request.Name, request.Type);
        await EnsureInnIsFreeAsync(client.Inn, excludeClientId: null, ct);

        clients.Add(client);
        await unitOfWork.SaveChangesAsync(ct);

        return client.ToDto();
    }

    public async Task<ClientDto> UpdateAsync(int id, ClientRequest request, CancellationToken ct = default)
    {
        var client = await GetExistingAsync(id, ct);
        await EnsureInnIsFreeAsync(request.Inn, excludeClientId: id, ct);

        client.Update(request.Inn, request.Name, request.Type);
        await unitOfWork.SaveChangesAsync(ct);

        return client.ToDto();
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var client = await GetExistingAsync(id, ct);

        // Учредители удаляются каскадно (настроено в ClientConfiguration)
        clients.Remove(client);
        await unitOfWork.SaveChangesAsync(ct);
    }

    private async Task<Client> GetExistingAsync(int id, CancellationToken ct) =>
        await clients.FindAsync(id, ct)
        ?? throw new NotFoundException($"Клиент с Id={id} не найден.");

    private async Task EnsureInnIsFreeAsync(string inn, int? excludeClientId, CancellationToken ct)
    {
        if (await clients.InnExistsAsync(inn, excludeClientId, ct))
            throw new ConflictException($"Клиент с ИНН {inn} уже существует.");
    }
}
