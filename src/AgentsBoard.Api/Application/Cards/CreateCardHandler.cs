using AgentsBoard.Api.Domain;

namespace AgentsBoard.Api.Application.Cards;

public sealed class CreateCardHandler(ICardRepository cards, TimeProvider time)
{
    public async Task<CreateCardOutcome> HandleAsync(CreateCardCommand command, CancellationToken cancellationToken)
    {
        var card = Card.Create(
            command.Key,
            command.Title,
            command.Description,
            command.Status,
            command.Phase,
            command.PendingGate,
            time.GetUtcNow());

        return await cards.TryAddAsync(card, cancellationToken)
            ? CreateCardOutcome.Success(card)
            : CreateCardOutcome.KeyExists;
    }
}
