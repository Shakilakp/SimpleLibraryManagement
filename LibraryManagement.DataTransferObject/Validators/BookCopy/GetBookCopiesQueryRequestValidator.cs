using FluentValidation;
using LibraryManagement.DataTransferObject.Queries.BookCopy;

namespace LibraryManagement.DataTransferObject.Validators.BookCopy
{
    public class GetBookCopiesQueryRequestValidator : AbstractValidator<GetBookCopiesQueryRequest>
    {
        public GetBookCopiesQueryRequestValidator()
        {
            RuleFor(x => x.BookId).NotEmpty().WithMessage("BookId is required.")
                                  .NotNull().WithMessage("BookId is required.");
        }
    }
}
