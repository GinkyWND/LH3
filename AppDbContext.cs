using Microsoft.EntityFrameworkCore;
using TeledocClients.Api.Application;
using TeledocClients.Api.Domain;

namespace TeledocClients.Api.Infrastructure;

/// <summary>Контекст EF Core. Одновременно реализует UnitOfWork.</summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<Client> Clients => Set<Client>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        // Конфигурации подхватываются автоматически из сборки
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
}
