using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace AgentsBoard.Mcp.Board;

public sealed class BoardApiClient(HttpClient http, ILogger<BoardApiClient> logger)
{
    private const string CardsPath = "api/cards";

    public Task<BoardResult<IReadOnlyList<BoardCard>>> ListAsync(CancellationToken cancellationToken) =>
        SendAsync<IReadOnlyList<BoardCard>>(HttpMethod.Get, CardsPath, body: null, key: null, cancellationToken);

    public Task<BoardResult<BoardCard>> GetAsync(string key, CancellationToken cancellationToken) =>
        SendAsync<BoardCard>(HttpMethod.Get, CardPath(key), body: null, key, cancellationToken);

    public Task<BoardResult<BoardCard>> CreateAsync(CreateCardBody body, CancellationToken cancellationToken) =>
        SendAsync<BoardCard>(HttpMethod.Post, CardsPath, body, body.Key, cancellationToken);

    public Task<BoardResult<BoardCard>> UpdateAsync(string key, UpdateCardBody body, CancellationToken cancellationToken) =>
        SendAsync<BoardCard>(HttpMethod.Patch, CardPath(key), body, key, cancellationToken);

    public Task<BoardResult<BoardCard>> SetStatusAsync(string key, string status, CancellationToken cancellationToken) =>
        SendAsync<BoardCard>(HttpMethod.Put, $"{CardPath(key)}/status", new ChangeStatusBody(status), key, cancellationToken);

    private static string CardPath(string key) => $"{CardsPath}/{Uri.EscapeDataString(key)}";

    private async Task<BoardResult<T>> SendAsync<T>(
        HttpMethod method,
        string path,
        object? body,
        string? key,
        CancellationToken cancellationToken)
        where T : class
    {
        using var request = new HttpRequestMessage(method, path);
        if (body is not null)
        {
            request.Content = JsonContent.Create(body, body.GetType(), options: BoardJson.Options);
        }

        try
        {
            using var response = await http.SendAsync(request, cancellationToken);
            return await ReadAsync<T>(response, key, cancellationToken);
        }
        catch (Exception exception) when (exception is HttpRequestException || IsTimeout(exception, cancellationToken))
        {
            logger.LogWarning("Board API request {Method} {Path} failed: {Reason}", method, path, exception.Message);
            return Failure<T>(BoardErrorKind.Unreachable, BoardErrorText.Unreachable(http.BaseAddress!));
        }
    }

    // HttpClient reports its own timeout as a cancellation; a cancellation asked for by the caller is not a timeout.
    private static bool IsTimeout(Exception exception, CancellationToken cancellationToken) =>
        exception is OperationCanceledException && !cancellationToken.IsCancellationRequested;

    private async Task<BoardResult<T>> ReadAsync<T>(HttpResponseMessage response, string? key, CancellationToken cancellationToken)
        where T : class
    {
        var statusCode = (int)response.StatusCode;
        if (response.IsSuccessStatusCode)
        {
            var value = await ReadJsonAsync<T>(response, cancellationToken);
            return value is null
                ? Failure<T>(BoardErrorKind.Unexpected, BoardErrorText.Unexpected(statusCode))
                : BoardResult<T>.Success(value);
        }

        if (response.StatusCode == HttpStatusCode.BadRequest
            && BoardErrorText.Validation(await ReadJsonAsync<ProblemDetailsBody>(response, cancellationToken)) is { } validation)
        {
            return Failure<T>(BoardErrorKind.Validation, validation);
        }

        return response.StatusCode switch
        {
            HttpStatusCode.NotFound when key is not null => Failure<T>(BoardErrorKind.NotFound, BoardErrorText.NotFound(key)),
            HttpStatusCode.Conflict when key is not null => Failure<T>(BoardErrorKind.Conflict, BoardErrorText.Conflict(key)),
            _ => Failure<T>(BoardErrorKind.Unexpected, BoardErrorText.Unexpected(statusCode)),
        };
    }

    private async Task<TBody?> ReadJsonAsync<TBody>(HttpResponseMessage response, CancellationToken cancellationToken)
        where TBody : class
    {
        try
        {
            return await response.Content.ReadFromJsonAsync<TBody>(BoardJson.Options, cancellationToken);
        }
        // ReadFromJsonAsync reports a Content-Type charset it cannot decode as InvalidOperationException.
        catch (Exception exception) when (exception is JsonException or InvalidOperationException)
        {
            logger.LogWarning(
                "Board API answered {StatusCode} with a body that is not the expected JSON: {Reason}",
                (int)response.StatusCode,
                exception.Message);
            return null;
        }
    }

    private static BoardResult<T> Failure<T>(BoardErrorKind kind, string message)
        where T : class =>
        BoardResult<T>.Failure(new BoardError(kind, message));
}
