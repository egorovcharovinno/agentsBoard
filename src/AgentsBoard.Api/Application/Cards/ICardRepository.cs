using AgentsBoard.Api.Domain;

namespace AgentsBoard.Api.Application.Cards;

public interface ICardRepository
{
    Task<IReadOnlyList<Card>> ListAsync(CancellationToken cancellationToken);

    Task<Card?> GetAsync(string key, CancellationToken cancellationToken);

    Task<Card?> FindForUpdateAsync(string key, CancellationToken cancellationToken);

    Task<bool> TryAddAsync(Card card, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
