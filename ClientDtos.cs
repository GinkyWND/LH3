using System.ComponentModel.DataAnnotations;
using TeledocClients.Api.Domain;

namespace TeledocClients.Api.Application;

/// <summary>
/// Запрос на создание или обновление клиента.
/// Здесь проверяется формат. Бизнес-правила (контрольная сумма ИНН, учредители) проверяет домен.
/// </summary>
public record ClientRequest(
    [property: Required(ErrorMessage = "ИНН обязателен.")]
    [property: RegularExpression(@"^[0-9]{10}$|^[0-9]{12}$", ErrorMessage = "ИНН: 10 цифр (ЮЛ) или 12 цифр (ИП).")]
    string Inn,

    [property: Required(ErrorMessage = "Наименование обязательно.")]
    [property: StringLength(300, MinimumLength = 2, ErrorMessage = "Наименование: от 2 до 300 символов.")]
    string Name,

    ClientType Type);

/// <summary>Клиент с учредителями (ответ для просмотра одного клиента).</summary>
public record ClientDto(
    int Id,
    string Inn,
    string Name,
    ClientType Type,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    IReadOnlyList<FounderDto> Founders);

/// <summary>Краткое представление клиента для списков.</summary>
public record ClientSummaryDto(
    int Id,
    string Inn,
    string Name,
    ClientType Type,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

/// <summary>Страница результатов. Пагинация заложена сразу, чтобы список не рос без ограничений.</summary>
public record PagedResult<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int TotalCount);
