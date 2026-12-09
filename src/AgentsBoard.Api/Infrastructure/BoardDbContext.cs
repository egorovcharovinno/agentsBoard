using AgentsBoard.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace AgentsBoard.Api.Infrastructure;

public sealed class BoardDbContext(DbContextOptions<BoardDbContext> options) : DbContext(options)
{
    public DbSet<Card> Cards => Set<Card>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfiguration(new CardConfiguration());
}
