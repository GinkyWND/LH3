using Microsoft.EntityFrameworkCore;
using TeledocClients.Api.Application;
using TeledocClients.Api.Domain;

namespace TeledocClients.Api.Infrastructure;

public class ClientRepository(AppDbContext db) : IClientRepository
{
    public Task<Client?> FindAsync(int id, CancellationToken ct = default) =>
        db.Clients
          .Include(c => c.Founders)
          .FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<(IReadOnlyList<Client> Items, int TotalCount)> SearchAsync(
        ClientType? type, int skip, int take, CancellationToken ct = default)
    {
        // Для списков трекинг не нужен, учредители не загружаются
        IQueryable<Client> query = db.Clients.AsNoTracking();

        if (type is not null)
            query = query.Where(c => c.Type == type.Value);

        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(c => c.Id).Skip(skip).Take(take).ToListAsync(ct);

        return (items, total);
    }

    public Task<bool> InnExistsAsync(string inn, int? excludeClientId, CancellationToken ct = default) =>
        db.Clients.AnyAsync(c => c.Inn == inn && c.Id != excludeClientId, ct);

    public void Add(Client client) => db.Clients.Add(client);

    public void Remove(Client client) => db.Clients.Remove(client);
}
