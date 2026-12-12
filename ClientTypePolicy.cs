namespace TeledocClients.Api.Domain;

/// <summary>
/// Стратегия правил для типа клиента (паттерн Strategy).
/// Новый тип (например, «Самозанятый») добавляется новым классом, без правок существующих.
/// </summary>
public abstract class ClientTypePolicy
{
    public abstract int InnLength { get; }
    public abstract bool SupportsFounders { get; }

    public static ClientTypePolicy For(ClientType type) => type switch
    {
        ClientType.LegalEntity => LegalEntityPolicy.Instance,
        ClientType.SoleProprietor => SoleProprietorPolicy.Instance,
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Неизвестный тип клиента.")
    };

    private sealed class LegalEntityPolicy : ClientTypePolicy
    {
        public static readonly LegalEntityPolicy Instance = new();

        public override int InnLength => InnRules.LegalEntityLength;
        public override bool SupportsFounders => true;
    }

    private sealed class SoleProprietorPolicy : ClientTypePolicy
    {
        public static readonly SoleProprietorPolicy Instance = new();

        public override int InnLength => InnRules.PersonLength;
        public override bool SupportsFounders => false;
    }
}
