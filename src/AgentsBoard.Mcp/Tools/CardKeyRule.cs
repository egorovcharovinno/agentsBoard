using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace AgentsBoard.Mcp.Tools;

// The key goes into the request path, so it is checked here before any request is built.
public static partial class CardKeyRule
{
    public static bool IsValid([NotNullWhen(true)] string? key) => key is not null && KeyRegex().IsMatch(key);

    // \z rather than $: in .NET, $ also matches before a trailing "\n", which would let "AB-7\n" through.
    [GeneratedRegex(@"^AB-[1-9][0-9]{0,8}\z", RegexOptions.CultureInvariant)]
    private static partial Regex KeyRegex();
}
