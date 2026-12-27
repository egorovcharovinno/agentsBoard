using System.Text.Json.Serialization;

namespace AgentsBoard.Mcp.Board;

// PATCH is partial: a null member is left out of the body (unchanged), an empty string is sent (clears the field).
public sealed record UpdateCardBody(
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Title,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Description,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Phase,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? PendingGate);
