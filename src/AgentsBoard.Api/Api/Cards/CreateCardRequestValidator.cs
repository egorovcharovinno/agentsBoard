using AgentsBoard.Api.Domain;
using FluentValidation;

namespace AgentsBoard.Api.Api.Cards;

public sealed class CreateCardRequestValidator : AbstractValidator<CreateCardRequest>
{
    public CreateCardRequestValidator()
    {
        RuleFor(r => r.Key)
            .Must(key => CardKey.TryParse(key, out _))
            .WithMessage($"Key must match {CardKey.Pattern}, e.g. AB-12.");
        RuleFor(r => r.Title).NotEmpty().MaximumLength(CardLimits.TitleMaxLength);
        RuleFor(r => r.Description).MaximumLength(CardLimits.DescriptionMaxLength);
        RuleFor(r => r.Status)
            .Must(status => status is null || CardStatusNames.TryParse(status, out _))
            .WithMessage($"Status must be one of: {CardStatusNames.Allowed}.");
        RuleFor(r => r.Phase).MaximumLength(CardLimits.PhaseMaxLength);
        RuleFor(r => r.PendingGate).MaximumLength(CardLimits.PendingGateMaxLength);
    }
}
