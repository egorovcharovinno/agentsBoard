namespace AgentsBoard.Mcp.Board;

public static class BoardErrorText
{
    // Validation text comes from the API and ends up in a tool result; the cap bounds what a wrong address can relay.
    private const int MaxValidationLength = 2000;

    public static string NotFound(string key) => $"Card {key} not found.";

    public static string Conflict(string key) => $"Card {key} already exists.";

    public static string Unexpected(int statusCode) => $"Board API returned {statusCode}.";

    public static string Unreachable(Uri address) =>
        $"Board API unreachable at {address.GetLeftPart(UriPartial.Path).TrimEnd('/')}. Is the API running?";

    // Null when the 400 body has nothing to show; the caller then reports the bare status.
    public static string? Validation(ProblemDetailsBody? problem)
    {
        var parts = new List<string>();
        if (!string.IsNullOrWhiteSpace(problem?.Title))
        {
            parts.Add(problem.Title);
        }

        if (problem?.Errors is { } errors)
        {
            foreach (var field in errors)
            {
                parts.Add($"{field.Key}: {string.Join(" ", field.Value ?? [])}");
            }
        }

        if (parts.Count == 0)
        {
            return null;
        }

        var text = string.Join(" ", parts);
        return text.Length <= MaxValidationLength ? text : text[..MaxValidationLength] + "...";
    }
}
