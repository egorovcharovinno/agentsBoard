using AgentsBoard.Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgentsBoard.Api.Infrastructure;

public sealed class CardConfiguration : IEntityTypeConfiguration<Card>
{
    public void Configure(EntityTypeBuilder<Card> builder)
    {
        builder.ToTable("Cards");
        builder.HasKey(c => c.Key);
        builder.Property(c => c.Key).HasMaxLength(CardKey.MaxLength);
        builder.HasIndex(c => c.KeyNumber).IsUnique();
        builder.Property(c => c.Title).HasMaxLength(CardLimits.TitleMaxLength).IsRequired();
        builder.Property(c => c.Description).HasMaxLength(CardLimits.DescriptionMaxLength);
        builder.Property(c => c.Status).HasConversion<string>().HasMaxLength(16);
        builder.Property(c => c.Phase).HasMaxLength(CardLimits.PhaseMaxLength);
        builder.Property(c => c.PendingGate).HasMaxLength(CardLimits.PendingGateMaxLength);
    }
}
