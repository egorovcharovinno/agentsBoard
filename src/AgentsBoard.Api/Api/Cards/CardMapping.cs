using AgentsBoard.Api.Application.Cards;
using AgentsBoard.Api.Domain;

namespace AgentsBoard.Api.Api.Cards;

public static class CardMapping
{
    public static CardResponse ToResponse(this Card card) => new(
        card.Key,
        card.Title,
        card.Description,
        card.Status.ToString(),
        card.Phase,
        card.PendingGate,
        card.CreatedAt,
        card.UpdatedAt);

    // Runs after CreateCardRequestValidator (ValidationFilter on the endpoint); a request that skipped it fails loudly.
    public static CreateCardCommand ToCommand(this CreateCardRequest request)
    {
        if (!CardKey.TryParse(request.Key, out var key) || request.Title is null)
        {
            throw new InvalidOperationException("CreateCardRequest reached mapping without validation.");
        }

        var status = CardStatusNames.TryParse(request.Status, out var parsed) ? parsed : CardStatus.ToDo;
        return new CreateCardCommand(key, request.Title, request.Description, status, request.Phase, request.PendingGate);
    }

    public static UpdateCardCommand ToCommand(this UpdateCardRequest request, string key) =>
        new(key, request.Title, request.Description, request.Phase, request.PendingGate);
}
