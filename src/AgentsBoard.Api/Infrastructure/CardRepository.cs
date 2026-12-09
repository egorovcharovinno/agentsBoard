using AgentsBoard.Api.Application.Cards;
using AgentsBoard.Api.Domain;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SQLitePCL;

namespace AgentsBoard.Api.Infrastructure;

public sealed class CardRepository(BoardDbContext db) : ICardRepository
{
    public async Task<IReadOnlyList<Card>> ListAsync(CancellationToken cancellationToken) =>
        await db.Cards.AsNoTracking().OrderBy(c => c.KeyNumber).ToListAsync(cancellationToken);

    public Task<Card?> GetAsync(string key, CancellationToken cancellationToken) =>
        db.Cards.AsNoTracking().SingleOrDefaultAsync(c => c.Key == key, cancellationToken);

    public Task<Card?> FindForUpdateAsync(string key, CancellationToken cancellationToken) =>
        db.Cards.SingleOrDefaultAsync(c => c.Key == key, cancellationToken);

    public async Task<bool> TryAddAsync(Card card, CancellationToken cancellationToken)
    {
        if (await db.Cards.AnyAsync(c => c.Key == card.Key, cancellationToken))
        {
            return false;
        }

        db.Cards.Add(card);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException ex) when (IsDuplicateKey(ex))
        {
            // A concurrent create of the same key won between the check and the insert.
            db.Entry(card).State = EntityState.Detached;
            return false;
        }
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken) => db.SaveChangesAsync(cancellationToken);

    private static bool IsDuplicateKey(DbUpdateException ex) =>
        ex.InnerException is SqliteException
        {
            SqliteExtendedErrorCode: raw.SQLITE_CONSTRAINT_PRIMARYKEY or raw.SQLITE_CONSTRAINT_UNIQUE,
        };
}
