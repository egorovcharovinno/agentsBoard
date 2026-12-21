using System.Diagnostics.CodeAnalysis;

namespace AgentsBoard.Mcp.Board;

public sealed class BoardResult<T>
    where T : class
{
    private BoardResult(T? value, BoardError? error)
    {
        Value = value;
        Error = error;
    }

    public T? Value { get; }

    public BoardError? Error { get; }

    [MemberNotNullWhen(true, nameof(Value))]
    [MemberNotNullWhen(false, nameof(Error))]
    public bool IsSuccess => Error is null;

    public static BoardResult<T> Success(T value) => new(value, null);

    public static BoardResult<T> Failure(BoardError error) => new(null, error);
}
