using AgentsBoard.Api.Domain;
using FluentValidation;

namespace AgentsBoard.Api.Api.Cards;

public sealed class ChangeStatusRequestValidator : AbstractValidator<ChangeStatusRequest>
{
    public ChangeStatusRequestValidator() =>
        RuleFor(r => r.Status)
            .Must(status => CardStatusNames.TryParse(status, out _))
            .WithMessage($"Status must be one of: {CardStatusNames.Allowed}.");
}
