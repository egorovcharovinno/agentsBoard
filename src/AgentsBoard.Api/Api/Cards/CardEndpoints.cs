using AgentsBoard.Api.Application.Cards;
using AgentsBoard.Api.Domain;
using Microsoft.AspNetCore.Http.HttpResults;

namespace AgentsBoard.Api.Api.Cards;

public static class CardEndpoints
{
    public static IEndpointRouteBuilder MapCardEndpoints(this IEndpointRouteBuilder app)
    {
        // Deliberately anonymous: a single-user tool that only listens on localhost (Urls, AllowedHosts).
        var cards = app.MapGroup("/api/cards").AllowAnonymous();

        cards.MapGet("", ListCards);
        cards.MapGet("/{key}", GetCard);
        cards.MapPost("", CreateCard).AddEndpointFilter<ValidationFilter<CreateCardRequest>>();
        cards.MapPatch("/{key}", UpdateCard).AddEndpointFilter<ValidationFilter<UpdateCardRequest>>();
        cards.MapPut("/{key}/status", ChangeStatus).AddEndpointFilter<ValidationFilter<ChangeStatusRequest>>();

        return app;
    }

    private static async Task<Ok<CardResponse[]>> ListCards(ListCardsHandler handler, CancellationToken cancellationToken)
    {
        var cards = await handler.HandleAsync(cancellationToken);
        return TypedResults.Ok(cards.Select(c => c.ToResponse()).ToArray());
    }

    private static async Task<Results<Ok<CardResponse>, ProblemHttpResult>> GetCard(
        string key,
        GetCardHandler handler,
        CancellationToken cancellationToken)
    {
        var card = await handler.HandleAsync(key, cancellationToken);
        return card is null ? NotFound(key) : TypedResults.Ok(card.ToResponse());
    }

    private static async Task<Results<Created<CardResponse>, ProblemHttpResult>> CreateCard(
        CreateCardRequest request,
        CreateCardHandler handler,
        CancellationToken cancellationToken)
    {
        var outcome = await handler.HandleAsync(request.ToCommand(), cancellationToken);
        if (!outcome.Created)
        {
            return TypedResults.Problem(
                title: "Card already exists",
                detail: $"A card with key '{request.Key}' already exists.",
                statusCode: StatusCodes.Status409Conflict);
        }

        return TypedResults.Created($"/api/cards/{outcome.Card.Key}", outcome.Card.ToResponse());
    }

    private static async Task<Results<Ok<CardResponse>, ProblemHttpResult>> UpdateCard(
        string key,
        UpdateCardRequest request,
        UpdateCardHandler handler,
        CancellationToken cancellationToken)
    {
        var card = await handler.HandleAsync(request.ToCommand(key), cancellationToken);
        return card is null ? NotFound(key) : TypedResults.Ok(card.ToResponse());
    }

    private static async Task<Results<Ok<CardResponse>, ProblemHttpResult>> ChangeStatus(
        string key,
        ChangeStatusRequest request,
        ChangeCardStatusHandler handler,
        CancellationToken cancellationToken)
    {
        if (!CardStatusNames.TryParse(request.Status, out var status))
        {
            throw new InvalidOperationException("ChangeStatusRequest reached the endpoint without validation.");
        }

        var card = await handler.HandleAsync(key, status, cancellationToken);
        return card is null ? NotFound(key) : TypedResults.Ok(card.ToResponse());
    }

    private static ProblemHttpResult NotFound(string key) => TypedResults.Problem(
        title: "Card not found",
        detail: $"No card with key '{key}'.",
        statusCode: StatusCodes.Status404NotFound);
}
