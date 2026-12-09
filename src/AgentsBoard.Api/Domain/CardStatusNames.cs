namespace AgentsBoard.Api.Domain;

public static class CardStatusNames
{
    public static readonly string Allowed = string.Join(", ", Enum.GetNames<CardStatus>());

    // Only exact enum names count: Enum.TryParse alone would also accept "1" or "todo".
    public static bool TryParse(string? value, out CardStatus status)
    {
        status = default;
        return value is not null
            && Enum.GetNames<CardStatus>().Contains(value, StringComparer.Ordinal)
            && Enum.TryParse(value, out status);
    }
}
