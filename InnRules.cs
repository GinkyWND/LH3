namespace TeledocClients.Api.Domain;

/// <summary>Проверка ИНН по алгоритму контрольных сумм ФНС.</summary>
public static class InnRules
{
    public const int LegalEntityLength = 10;
    public const int PersonLength = 12;

    private static readonly int[] Weights10 = [2, 4, 10, 3, 5, 9, 4, 6, 8];
    private static readonly int[] Weights12First = [7, 2, 4, 10, 3, 5, 9, 4, 6, 8];
    private static readonly int[] Weights12Second = [3, 7, 2, 4, 10, 3, 5, 9, 4, 6, 8];

    /// <summary>Возвращает очищенный ИНН или бросает DomainException.</summary>
    public static string Ensure(string? value, int expectedLength)
    {
        var inn = value?.Trim() ?? string.Empty;
        if (!IsValid(inn, expectedLength))
            throw new DomainException(
                $"Некорректный ИНН «{inn}»: нужно {expectedLength} цифр с верной контрольной суммой.");

        return inn;
    }

    public static bool IsValid(string inn, int expectedLength)
    {
        if (inn.Length != expectedLength || !inn.All(char.IsAsciiDigit))
            return false;

        var digits = inn.Select(c => c - '0').ToArray();

        return expectedLength switch
        {
            LegalEntityLength => ControlDigit(digits, Weights10) == digits[9],
            PersonLength =>
                ControlDigit(digits, Weights12First) == digits[10] &&
                ControlDigit(digits, Weights12Second) == digits[11],
            _ => false
        };
    }

    private static int ControlDigit(int[] digits, int[] weights)
    {
        int sum = 0;
        for (int i = 0; i < weights.Length; i++)
            sum += digits[i] * weights[i];

        return sum % 11 % 10;
    }
}
