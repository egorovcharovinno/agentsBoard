namespace AgentsBoard.Mcp.Board;

// The two members of the API's RFC 7807 answer that are shown to the caller.
public sealed record ProblemDetailsBody
{
    public string? Title { get; init; }
    public IReadOnlyDictionary<string, string[]?>? Errors { get; init; }
}
