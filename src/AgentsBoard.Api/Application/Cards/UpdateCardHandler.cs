using AgentsBoard.Api.Domain;

namespace AgentsBoard.Api.Application.Cards;

public sealed class UpdateCardHandler(ICardRepository cards, TimeProvider time)
{
    public async Task<Card?> HandleAsync(UpdateCardCommand command, CancellationToken cancellationToken)
    {
        var card = await cards.FindForUpdateAsync(command.Key, cancellationToken);
        if (card is null)
        {
            return null;
        }

        if (card.Update(command.Title, command.Description, command.Phase, command.PendingGate, time.GetUtcNow()))
        {
            await cards.SaveChangesAsync(cancellationToken);
        }

        return card;
    }
}
