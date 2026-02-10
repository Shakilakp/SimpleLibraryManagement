using FluentValidation;
using LibraryManagement.DataTransferObject.Commands.BookCopy;

namespace LibraryManagement.DataTransferObject.Validators.BookCopy
{
    public class AddBookCopyCommandRequestValidator : AbstractValidator<AddBookCopyCommandRequest>
    {
        public AddBookCopyCommandRequestValidator()
        {
            RuleFor(x => x.BookId).NotEmpty().WithMessage("BookId is required.")
                                  .NotNull().WithMessage("BookId is required.");
        }
    }
}
