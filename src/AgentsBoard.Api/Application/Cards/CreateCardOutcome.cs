using System.Diagnostics.CodeAnalysis;
using AgentsBoard.Api.Domain;

namespace AgentsBoard.Api.Application.Cards;

public sealed class CreateCardOutcome
{
    private CreateCardOutcome(Card? card) => Card = card;

    public static CreateCardOutcome KeyExists { get; } = new(null);

    public Card? Card { get; }

    [MemberNotNullWhen(true, nameof(Card))]
    public bool Created => Card is not null;

    public static CreateCardOutcome Success(Card card) => new(card);
}
