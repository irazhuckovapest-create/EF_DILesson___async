using EF_DILesson.Contracts;
using FluentValidation;

namespace EF_DILesson.Validators
{
    public class CreateSessionRequestValidator : AbstractValidator<CreateSessionRequest>
    {
        public CreateSessionRequestValidator()
        {
            RuleFor(x => x.MovieId).GreaterThan(0).WithMessage("Оберіть фільм");
            RuleFor(x => x.HallName)
                .NotEmpty().WithMessage("Вкажіть назву залу")
                .MaximumLength(100).WithMessage("Назва залу задовга");
            RuleFor(x => x.Price).InclusiveBetween(0m, 100000m).WithMessage("Ціна має бути від 0 до 100000");
            RuleFor(x => x.AvailableSeats).GreaterThanOrEqualTo(0).WithMessage("Кількість місць не може бути від'ємною");
        }
    }

    public class UpdateSessionRequestValidator : AbstractValidator<UpdateSessionRequest>
    {
        public UpdateSessionRequestValidator() => Include(new CreateSessionRequestValidator());
    }
}