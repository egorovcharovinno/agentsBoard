using AgentsBoard.Api.Domain;

namespace AgentsBoard.Api.Application.Cards;

public sealed class GetCardHandler(ICardRepository cards)
{
    public Task<Card?> HandleAsync(string key, CancellationToken cancellationToken) =>
        cards.GetAsync(key, cancellationToken);
}
