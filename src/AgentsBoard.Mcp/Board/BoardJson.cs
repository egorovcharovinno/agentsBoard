using System.Text.Encodings.Web;
using System.Text.Json;

namespace AgentsBoard.Mcp.Board;

public static class BoardJson
{
    // One set of options for request bodies, API responses and tool results: camelCase as in the REST contract.
    // The relaxed encoder keeps card text in any language and the "+00:00" of timestamps readable instead of
    // \uXXXX escapes; the output is JSON for an HTTP body or a tool result, never markup.
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        RespectNullableAnnotations = true,
    };
}
