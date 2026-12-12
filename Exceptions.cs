namespace TeledocClients.Api.Domain;

/// <summary>Нарушение бизнес-правила (HTTP 422).</summary>
public class DomainException(string message) : Exception(message) { }

/// <summary>Ресурс не найден (HTTP 404).</summary>
public class NotFoundException(string message) : Exception(message) { }

/// <summary>Конфликт данных, например дублирующийся ИНН (HTTP 409).</summary>
public class ConflictException(string message) : Exception(message) { }
