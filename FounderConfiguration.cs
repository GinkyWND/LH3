using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeledocClients.Api.Domain;

namespace TeledocClients.Api.Infrastructure;

public class FounderConfiguration : IEntityTypeConfiguration<Founder>
{
    public void Configure(EntityTypeBuilder<Founder> builder)
    {
        builder.ToTable("Founders");
        builder.HasKey(f => f.Id);

        builder.Property(f => f.Inn).HasMaxLength(12).IsRequired();
        builder.Property(f => f.FullName).HasMaxLength(300).IsRequired();

        // Один учредитель с данным ИНН не может повторяться у одного клиента
        builder.HasIndex(f => new { f.ClientId, f.Inn }).IsUnique();
    }
}
