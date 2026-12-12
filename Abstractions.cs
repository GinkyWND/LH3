using TeledocClients.Api.Domain;

namespace TeledocClients.Api.Application;

/// <summary>Репозиторий агрегата «Клиент». Учредители загружаются вместе с клиентом.</summary>
public interface IClientRepository
{
    Task<Client?> FindAsync(int id, CancellationToken ct = default);

    Task<(IReadOnlyList<Client> Items, int TotalCount)> SearchAsync(
        ClientType? type, int skip, int take, CancellationToken ct = default);

    Task<bool> InnExistsAsync(string inn, int? excludeClientId, CancellationToken ct = default);

    void Add(Client client);
    void Remove(Client client);
}

/// <summary>Единица работы: все изменения сохраняются одной транзакцией.</summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
