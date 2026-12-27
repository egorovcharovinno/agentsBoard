namespace AgentsBoard.Mcp.Board;

public sealed record BoardError(BoardErrorKind Kind, string Message);
