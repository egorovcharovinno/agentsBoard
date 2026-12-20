using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.RegularExpressions;

namespace AgentsBoard.Api.Domain;

// The key is the Outstaff kit's ticket key (AB-<number>); the number drives board ordering.
public readonly partial record struct CardKey(string Value, int Number)
{
    public const string Pattern = "^AB-[1-9][0-9]{0,8}$";
    public const int MaxLength = 12;

    public static bool TryParse([NotNullWhen(true)] string? value, out CardKey key)
    {
        if (value is null || !KeyRegex().IsMatch(value))
        {
            key = default;
            return false;
        }

        key = new CardKey(value, int.Parse(value.AsSpan(3), NumberStyles.None, CultureInfo.InvariantCulture));
        return true;
    }

    // \z rather than Pattern's $: in .NET, $ also matches before a trailing "\n", which would let "AB-7\n" through.
    [GeneratedRegex(@"^AB-[1-9][0-9]{0,8}\z", RegexOptions.CultureInvariant)]
    private static partial Regex KeyRegex();
}
