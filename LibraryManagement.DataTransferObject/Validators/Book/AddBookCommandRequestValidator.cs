using FluentValidation;
using LibraryManagement.DataTransferObject.Commands.Book;

namespace LibraryManagement.DataTransferObject.Validators.Book
{
    public class AddBookCommandRequestValidator : AbstractValidator<AddBookCommandRequest>
    {
        public AddBookCommandRequestValidator()
        {
            RuleFor(x => x.ISBN).NotEmpty().WithMessage("ISBN is required.")
                                .Length(10, 13).WithMessage("ISBN must be 10–13 characters.");

            RuleFor(x => x.Title).NotEmpty().WithMessage("Title is required.");

            RuleFor(x => x.Author).NotEmpty().WithMessage("Author is required.");

            RuleFor(x => x.PublishedYear).GreaterThanOrEqualTo(1800).WithMessage("Published year has to be later than 1800.")
                                         .LessThanOrEqualTo(DateTime.Now.Year).WithMessage("Published year cannot be in the future.");
        }
    }
}
