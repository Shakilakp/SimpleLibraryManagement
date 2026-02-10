using FluentValidation;
using LibraryManagement.DataTransferObject.Commands.Book;

namespace LibraryManagement.DataTransferObject.Validators.Book
{
    public class UpdateBookCommandRequestValidator : AbstractValidator<UpdateBookCommandRequest>
    {
        public UpdateBookCommandRequestValidator()
        {
            RuleFor(x => x.BookId).NotNull().WithMessage("BookId is required.")
                                  .NotEmpty().WithMessage("BookId is required.");

            RuleFor(x => x.ISBN).Length(10, 13).When(x => x.ISBN != null).WithMessage("ISBN must be 10–13 characters.");

            RuleFor(x => x.PublishedYear).LessThanOrEqualTo(DateTime.Now.Year).When(x => x.PublishedYear != null || x.PublishedYear != 0).WithMessage("Published year cannot be in the future.")
                                         .GreaterThanOrEqualTo(1800).When(x => x.PublishedYear != null || x.PublishedYear != 0).WithMessage("Published year has to be later than 1800.");

            RuleFor(x => x).Must(x => x.ISBN != null || x.Title != null || x.Author != null || x.PublishedYear != null)
                           .WithMessage("At least one field must be provided for update.");
        }
    }
}
