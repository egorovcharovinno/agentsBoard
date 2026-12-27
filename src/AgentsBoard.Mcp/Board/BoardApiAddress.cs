using System.Diagnostics.CodeAnalysis;

namespace AgentsBoard.Mcp.Board;

public static class BoardApiAddress
{
    public const string EnvironmentVariable = "AGENTSBOARD_API_URL";
    public const string Default = "http://localhost:5080";

    public static bool TryParse(string? value, [NotNullWhen(true)] out Uri? address)
    {
        address = null;
        var candidate = string.IsNullOrWhiteSpace(value) ? Default : value.Trim();

        if (!Uri.TryCreate(candidate, UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
            || uri.UserInfo.Length > 0
            || uri.Query.Length > 0
            || uri.Fragment.Length > 0)
        {
            return false;
        }

        // Request paths are relative ("api/cards"), so the base path has to end with a slash to be kept.
        address = uri.AbsolutePath.EndsWith('/')
            ? uri
            : new UriBuilder(uri) { Path = uri.AbsolutePath + "/" }.Uri;
        return true;
    }
}
