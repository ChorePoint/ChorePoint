using FluentValidation;

namespace ChorePoint.Application.RequestHandlers.Chore.GetChoreCompletionEligibilityById;

public class GetChoreCompletionEligibilityByIdValidator : AbstractValidator<GetChoreCompletionEligibilityByIdQuery>
{
    public GetChoreCompletionEligibilityByIdValidator()
    {
        RuleFor(x => x.ChoreId).NotEmpty().WithMessage("ChoreId is required");
    }
}
