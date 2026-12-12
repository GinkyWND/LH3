using System.ComponentModel.DataAnnotations;

namespace TeledocClients.Api.Application;

public record FounderRequest(
    [property: Required(ErrorMessage = "ИНН учредителя обязателен.")]
    [property: RegularExpression(@"^[0-9]{12}$", ErrorMessage = "ИНН учредителя: 12 цифр.")]
    string Inn,

    [property: Required(ErrorMessage = "ФИО обязательно.")]
    [property: StringLength(300, MinimumLength = 3, ErrorMessage = "ФИО: от 3 до 300 символов.")]
    string FullName);

public record FounderDto(
    int Id,
    string Inn,
    string FullName,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);
