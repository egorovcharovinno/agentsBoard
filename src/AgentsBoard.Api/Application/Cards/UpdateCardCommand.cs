namespace AgentsBoard.Api.Application.Cards;

public sealed record UpdateCardCommand(
    string Key,
    string? Title,
    string? Description,
    string? Phase,
    string? PendingGate);
