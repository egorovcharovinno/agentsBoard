namespace AgentsBoard.Api.Api.Cards;

public sealed record UpdateCardRequest(
    string? Title,
    string? Description,
    string? Phase,
    string? PendingGate);
