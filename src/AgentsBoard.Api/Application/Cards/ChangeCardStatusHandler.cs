using AgentsBoard.Api.Domain;

namespace AgentsBoard.Api.Application.Cards;

public sealed class ChangeCardStatusHandler(ICardRepository cards, TimeProvider time)
{
    public async Task<Card?> HandleAsync(string key, CardStatus status, CancellationToken cancellationToken)
    {
        var card = await cards.FindForUpdateAsync(key, cancellationToken);
        if (card is not null && card.ChangeStatus(status, time.GetUtcNow()))
        {
            await cards.SaveChangesAsync(cancellationToken);
        }

        return card;
    }
}
