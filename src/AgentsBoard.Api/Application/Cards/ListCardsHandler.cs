using AgentsBoard.Api.Domain;

namespace AgentsBoard.Api.Application.Cards;

public sealed class ListCardsHandler(ICardRepository cards)
{
    public Task<IReadOnlyList<Card>> HandleAsync(CancellationToken cancellationToken) =>
        cards.ListAsync(cancellationToken);
}
