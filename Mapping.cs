using TeledocClients.Api.Domain;

namespace TeledocClients.Api.Application;

/// <summary>Преобразование доменных сущностей в DTO. Сущности не уходят наружу.</summary>
public static class Mapping
{
    public static ClientSummaryDto ToSummaryDto(this Client client) =>
        new(client.Id, client.Inn, client.Name, client.Type, client.CreatedAt, client.UpdatedAt);

    public static ClientDto ToDto(this Client client) =>
        new(client.Id, client.Inn, client.Name, client.Type, client.CreatedAt, client.UpdatedAt,
            client.Founders.Select(f => f.ToDto()).ToList());

    public static FounderDto ToDto(this Founder founder) =>
        new(founder.Id, founder.Inn, founder.FullName, founder.CreatedAt, founder.UpdatedAt);
}
