namespace TeledocClients.Api.Domain;

public enum ClientType
{
    /// <summary>Юридическое лицо. ИНН — 10 цифр.</summary>
    LegalEntity,

    /// <summary>Индивидуальный предприниматель. ИНН — 12 цифр.</summary>
    SoleProprietor
}

/// <summary>Базовый класс с метаданными аудита. Даты заполняются доменом автоматически.</summary>
public abstract class Entity
{
    public int Id { get; protected set; }
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; private set; } = DateTimeOffset.UtcNow;

    protected void Touch() => UpdatedAt = DateTimeOffset.UtcNow;
}

/// <summary>
/// Клиент (ЮЛ или ИП) — корень агрегата.
/// Учредители изменяются только через Client, поэтому инварианты не обходятся.
/// </summary>
public class Client : Entity
{
    private const int MaxNameLength = 300;
    private readonly List<Founder> _founders = [];

    private Client() { } // для EF Core

    public Client(string inn, string name, ClientType type)
    {
        Inn = InnRules.Ensure(inn, ClientTypePolicy.For(type).InnLength);
        Name = EnsureName(name);
        Type = type;
    }

    public string Inn { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public ClientType Type { get; private set; }

    public IReadOnlyList<Founder> Founders => _founders.AsReadOnly();

    public void Update(string inn, string name, ClientType type)
    {
        var policy = ClientTypePolicy.For(type);
        var newInn = InnRules.Ensure(inn, policy.InnLength);
        var newName = EnsureName(name);

        // ИП не может иметь учредителей, поэтому смена типа блокируется, пока они есть
        if (!policy.SupportsFounders && _founders.Count > 0)
            throw new DomainException("Нельзя перевести клиента в тип ИП, пока у него есть учредители.");

        Inn = newInn;
        Name = newName;
        Type = type;
        Touch();
    }

    public Founder GetFounder(int founderId) =>
        _founders.FirstOrDefault(f => f.Id == founderId)
        ?? throw new NotFoundException($"Учредитель с Id={founderId} не найден.");

    public Founder AddFounder(string inn, string fullName)
    {
        EnsureSupportsFounders();

        var founder = new Founder(inn, fullName);
        EnsureFounderInnIsFree(founder.Inn, exceptFounderId: null);

        _founders.Add(founder);
        return founder;
    }

    public void UpdateFounder(int founderId, string inn, string fullName)
    {
        EnsureSupportsFounders();

        var founder = GetFounder(founderId);
        var validInn = Founder.ValidInn(inn);
        EnsureFounderInnIsFree(validInn, exceptFounderId: founderId);

        founder.Update(validInn, fullName);
    }

    public void RemoveFounder(int founderId) =>
        _founders.Remove(GetFounder(founderId));

    private void EnsureSupportsFounders()
    {
        if (!ClientTypePolicy.For(Type).SupportsFounders)
            throw new DomainException("Индивидуальный предприниматель не может иметь учредителей.");
    }

    private void EnsureFounderInnIsFree(string inn, int? exceptFounderId)
    {
        if (_founders.Any(f => f.Inn == inn && f.Id != exceptFounderId))
            throw new ConflictException($"Учредитель с ИНН {inn} уже добавлен к этому клиенту.");
    }

    private static string EnsureName(string? name)
    {
        var value = name?.Trim() ?? string.Empty;
        if (value.Length is < 2 or > MaxNameLength)
            throw new DomainException($"Наименование должно содержать от 2 до {MaxNameLength} символов.");
        return value;
    }
}

/// <summary>Учредитель — физическое лицо (ИНН — 12 цифр). Существует только внутри клиента.</summary>
public class Founder : Entity
{
    private const int MaxNameLength = 300;

    private Founder() { } // для EF Core

    internal Founder(string inn, string fullName)
    {
        Inn = ValidInn(inn);
        FullName = ValidFullName(fullName);
    }

    public int ClientId { get; private set; }
        public string Inn { get; private set; } = string.Empty;
    public string FullName { get; private set; } = string.Empty;

    internal static string ValidInn(string? inn) => InnRules.Ensure(inn, InnRules.PersonLength);

    internal void Update(string inn, string fullName)
    {
        Inn = ValidInn(inn);
        FullName = ValidFullName(fullName);
        Touch();
    }

    private static string ValidFullName(string? fullName)
    {
        var value = fullName?.Trim() ?? string.Empty;
        if (value.Length is < 3 or > MaxNameLength)
            throw new DomainException($"ФИО должно содержать от 3 до {MaxNameLength} символов.");
        return value;
    }
}

