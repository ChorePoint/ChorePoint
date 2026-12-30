using FluentValidation;

namespace ChorePoint.Application.RequestHandlers.Chore.GetChoreCanBeCompletedById;

public class GetChoreCanBeCompletedByIdValidator : AbstractValidator<GetChoreCanBeCompletedByIdQuery>
{
    public GetChoreCanBeCompletedByIdValidator()
    {
        RuleFor(x => x.ChoreId).NotEmpty().WithMessage("ChoreId is required");
    }
}
