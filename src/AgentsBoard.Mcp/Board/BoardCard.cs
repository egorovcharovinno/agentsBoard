namespace AgentsBoard.Mcp.Board;

// Status and timestamps stay strings: the server relays them and never computes on them.
public sealed record BoardCard
{
    public required string Key { get; init; }
    public required string Title { get; init; }
    public string? Description { get; init; }
    public required string Status { get; init; }
    public string? Phase { get; init; }
    public string? PendingGate { get; init; }
    public required string CreatedAt { get; init; }
    public required string UpdatedAt { get; init; }
}
