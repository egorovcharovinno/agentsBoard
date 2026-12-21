using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using AgentsBoard.Mcp.Board;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace AgentsBoard.Mcp.Tools;

[McpServerToolType]
public sealed class CardTools(BoardApiClient board, ILogger<CardTools> logger)
{
    private const string ListCards = "list_cards";
    private const string GetCard = "get_card";
    private const string CreateCard = "create_card";
    private const string UpdateCard = "update_card";
    private const string SetCardStatus = "set_card_status";

    private const string KeyHelp = "Card key in the form AB-<number>, for example AB-12. Case-sensitive.";
    private const int MaxEchoedKeyLength = 20;

    [McpServerTool(Name = ListCards, ReadOnly = true, OpenWorld = false)]
    [Description(
        "Lists every card on the agentsBoard task board, ordered by key number. Returns a JSON array of cards " +
        "(key, title, description, status, phase, pendingGate, createdAt, updatedAt).")]
    public async Task<CallToolResult> ListCardsAsync(CancellationToken cancellationToken) =>
        Complete(ListCards, key: null, await board.ListAsync(cancellationToken));

    [McpServerTool(Name = GetCard, ReadOnly = true, OpenWorld = false)]
    [Description("Returns one card of the agentsBoard task board as JSON. Fails when no card has that key.")]
    public async Task<CallToolResult> GetCardAsync(
        [Description(KeyHelp)] string key,
        CancellationToken cancellationToken) =>
        RejectKey(GetCard, key)
        ?? Complete(GetCard, key, await board.GetAsync(key, cancellationToken));

    [McpServerTool(Name = CreateCard, Destructive = false, OpenWorld = false)]
    [Description(
        "Creates a card on the agentsBoard task board and returns it as JSON. The key is the ticket key and cannot " +
        "be changed later. Fails when the key is already taken: use update_card or set_card_status for an existing card.")]
    public async Task<CallToolResult> CreateCardAsync(
        [Description(KeyHelp)] string key,
        [Description("Card title, 1 to 200 characters, not blank.")] string title,
        [Description("Longer text, up to 10000 characters.")] string? description = null,
        [Description("Column the card starts in. Defaults to ToDo.")]
        [AllowedValues(CardStatusNames.ToDo, CardStatusNames.InProgress, CardStatusNames.Done)] string? status = null,
        [Description("Current work phase, free text up to 100 characters, for example 'plan'.")] string? phase = null,
        [Description("What the card is waiting for, free text up to 200 characters, for example 'plan approval'.")] string? pendingGate = null,
        CancellationToken cancellationToken = default) =>
        RejectKey(CreateCard, key)
        ?? Complete(
            CreateCard,
            key,
            await board.CreateAsync(new CreateCardBody(key, title, description, status, phase, pendingGate), cancellationToken));

    [McpServerTool(Name = UpdateCard, Idempotent = true, OpenWorld = false)]
    [Description(
        "Changes the title, description, phase or pending gate of an existing card and returns the card as JSON. " +
        "Leave an argument out to keep that field; pass an empty string to clear description, phase or pendingGate. " +
        "The title cannot be cleared. To move the card to another column use set_card_status.")]
    public async Task<CallToolResult> UpdateCardAsync(
        [Description(KeyHelp)] string key,
        [Description("New title, 1 to 200 characters, not blank.")] string? title = null,
        [Description("New description, up to 10000 characters. An empty string clears it.")] string? description = null,
        [Description("New work phase, up to 100 characters. An empty string clears it.")] string? phase = null,
        [Description("New pending gate, up to 200 characters. An empty string clears it.")] string? pendingGate = null,
        CancellationToken cancellationToken = default) =>
        RejectKey(UpdateCard, key)
        ?? Complete(
            UpdateCard,
            key,
            await board.UpdateAsync(key, new UpdateCardBody(title, description, phase, pendingGate), cancellationToken));

    [McpServerTool(Name = SetCardStatus, Idempotent = true, OpenWorld = false)]
    [Description("Moves a card to another column of the agentsBoard task board and returns the card as JSON. Any transition is allowed.")]
    public async Task<CallToolResult> SetCardStatusAsync(
        [Description(KeyHelp)] string key,
        [Description("Target column.")]
        [AllowedValues(CardStatusNames.ToDo, CardStatusNames.InProgress, CardStatusNames.Done)] string status,
        CancellationToken cancellationToken) =>
        RejectKey(SetCardStatus, key)
        ?? Complete(SetCardStatus, key, await board.SetStatusAsync(key, status, cancellationToken));

    private CallToolResult? RejectKey(string tool, string? key)
    {
        if (CardKeyRule.IsValid(key))
        {
            return null;
        }

        // The rejected value is not logged: it is arbitrary caller text.
        logger.LogWarning("{Tool}: invalid card key, no request sent", tool);
        var shown = key ?? string.Empty;
        if (shown.Length > MaxEchoedKeyLength)
        {
            shown = shown[..MaxEchoedKeyLength] + "...";
        }

        return Text($"Invalid card key '{shown}': expected AB-<number>, for example AB-12.", isError: true);
    }

    private CallToolResult Complete<T>(string tool, string? key, BoardResult<T> result)
        where T : class
    {
        if (!result.IsSuccess)
        {
            logger.LogWarning("{Tool} {CardKey}: {Outcome}", tool, key ?? "-", result.Error.Kind);
            return Text(result.Error.Message, isError: true);
        }

        logger.LogInformation("{Tool} {CardKey}: ok", tool, key ?? "-");
        return Text(JsonSerializer.Serialize(result.Value, BoardJson.Options), isError: false);
    }

    private static CallToolResult Text(string text, bool isError) => new()
    {
        Content = [new TextContentBlock { Text = text }],
        IsError = isError,
    };
}
