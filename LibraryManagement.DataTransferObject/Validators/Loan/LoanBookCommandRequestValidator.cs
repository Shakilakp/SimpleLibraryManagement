using FluentValidation;
using LibraryManagement.DataTransferObject.Commands.Loan;

namespace LibraryManagement.DataTransferObject.Validators.Loan
{
    public class LoanBookCommandRequestValidator : AbstractValidator<LoanBookCommandRequest>
    {
        public LoanBookCommandRequestValidator()
        {
            RuleFor(x => x.BookId).NotEmpty().WithMessage("BookId is required")
                                    .NotNull().WithMessage("BookId is required");

            RuleFor(x => x.UserName).NotEmpty().WithMessage("UserName is required");
        }
    }
}
