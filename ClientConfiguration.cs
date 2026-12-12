using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeledocClients.Api.Domain;

namespace TeledocClients.Api.Infrastructure;

public class ClientConfiguration : IEntityTypeConfiguration<Client>
{
    public void Configure(EntityTypeBuilder<Client> builder)
    {
        builder.ToTable("Clients");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Inn).HasMaxLength(12).IsRequired();
        // Уникальность ИНН гарантируется и на уровне БД (защита от гонок)
        builder.HasIndex(c => c.Inn).IsUnique();

        builder.Property(c => c.Name).HasMaxLength(300).IsRequired();

        // Тип хранится строкой: в БД и в API читается «LegalEntity», а не число
        builder.Property(c => c.Type).HasConversion<string>().HasMaxLength(20);

        builder.HasMany(c => c.Founders)
               .WithOne()
               .HasForeignKey(f => f.ClientId)
               .OnDelete(DeleteBehavior.Cascade);

        // EF записывает данные в поле _founders, минуя публичное свойство
        builder.Navigation(c => c.Founders)
               .HasField("_founders")
               .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
