namespace AgentsBoard.Api.Domain;

public sealed class Card
{
    private Card()
    {
    }

    public string Key { get; private set; } = string.Empty;

    public int KeyNumber { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public CardStatus Status { get; private set; }

    public string? Phase { get; private set; }

    public string? PendingGate { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset UpdatedAt { get; private set; }

    public static Card Create(
        CardKey key,
        string title,
        string? description,
        CardStatus status,
        string? phase,
        string? pendingGate,
        DateTimeOffset now) => new()
        {
            Key = key.Value,
            KeyNumber = key.Number,
            Title = title,
            Description = BlankToNull(description),
            Status = status,
            Phase = BlankToNull(phase),
            PendingGate = BlankToNull(pendingGate),
            CreatedAt = now,
            UpdatedAt = now,
        };

    // null leaves a field as it is; a blank string clears an optional field.
    public bool Update(string? title, string? description, string? phase, string? pendingGate, DateTimeOffset now)
    {
        var newTitle = title ?? Title;
        var newDescription = description is null ? Description : BlankToNull(description);
        var newPhase = phase is null ? Phase : BlankToNull(phase);
        var newPendingGate = pendingGate is null ? PendingGate : BlankToNull(pendingGate);

        if (newTitle == Title && newDescription == Description && newPhase == Phase && newPendingGate == PendingGate)
        {
            return false;
        }

        Title = newTitle;
        Description = newDescription;
        Phase = newPhase;
        PendingGate = newPendingGate;
        UpdatedAt = now;
        return true;
    }

    public bool ChangeStatus(CardStatus status, DateTimeOffset now)
    {
        if (status == Status)
        {
            return false;
        }

        Status = status;
        UpdatedAt = now;
        return true;
    }

    private static string? BlankToNull(string? value) => string.IsNullOrWhiteSpace(value) ? null : value;
}
