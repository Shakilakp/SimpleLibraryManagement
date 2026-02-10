using FluentValidation;
using LibraryManagement.DataTransferObject.Commands.Loan;

namespace LibraryManagement.DataTransferObject.Validators.Loan
{
    public class ReturnBookCommandRequestValidator : AbstractValidator<ReturnBookCommandRequest>
    {
        public ReturnBookCommandRequestValidator()
        {
            RuleFor(x => x.LoanId).NotEmpty().WithMessage("LoanId is required")
                        .NotNull().WithMessage("LoanId is required");

        }
    }
}
