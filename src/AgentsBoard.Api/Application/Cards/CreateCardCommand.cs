using AgentsBoard.Api.Domain;

namespace AgentsBoard.Api.Application.Cards;

public sealed record CreateCardCommand(
    CardKey Key,
    string Title,
    string? Description,
    CardStatus Status,
    string? Phase,
    string? PendingGate);
