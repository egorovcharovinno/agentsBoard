namespace AgentsBoard.Api.Api.Cards;

public sealed record CreateCardRequest(
    string? Key,
    string? Title,
    string? Description,
    string? Status,
    string? Phase,
    string? PendingGate);
