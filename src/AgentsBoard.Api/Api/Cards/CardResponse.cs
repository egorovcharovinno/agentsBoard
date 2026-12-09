namespace AgentsBoard.Api.Api.Cards;

public sealed record CardResponse(
    string Key,
    string Title,
    string? Description,
    string Status,
    string? Phase,
    string? PendingGate,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);
