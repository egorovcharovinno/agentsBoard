using AgentsBoard.Api.Domain;
using FluentValidation;

namespace AgentsBoard.Api.Api.Cards;

public sealed class UpdateCardRequestValidator : AbstractValidator<UpdateCardRequest>
{
    public UpdateCardRequestValidator()
    {
        RuleFor(r => r.Title).NotEmpty().MaximumLength(CardLimits.TitleMaxLength).When(r => r.Title is not null);
        RuleFor(r => r.Description).MaximumLength(CardLimits.DescriptionMaxLength);
        RuleFor(r => r.Phase).MaximumLength(CardLimits.PhaseMaxLength);
        RuleFor(r => r.PendingGate).MaximumLength(CardLimits.PendingGateMaxLength);
    }
}
