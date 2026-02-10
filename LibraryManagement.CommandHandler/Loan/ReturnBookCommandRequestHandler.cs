using LibraryManagement.CommandHandler.Base;
using LibraryManagement.DataTransferObject.Commands.Loan;
using LibraryManagement.PersistenceContract.EntityContract;
using LibraryManagement.SharedData.BaseApiResult;
using LibraryManagement.SharedData.Dictionaries;
using MediatR;

namespace LibraryManagement.CommandHandler.Loan
{
    public class ReturnBookCommandRequestHandler : BaseCommandHandler<ReturnBookCommandRequest, ApiResult>
    {
        private readonly IBookCopyRepository _bookCopyRepository;
        private readonly ILoanRepository _loanRepository;
        public ReturnBookCommandRequestHandler(IBookCopyRepository bookCopyRepository, ILoanRepository loanRepository, IMediator mediator) : base(mediator)
        {
            _bookCopyRepository = bookCopyRepository;
            _loanRepository = loanRepository;
        }

        protected override async Task<ApiResult> ExecuteAsync(ReturnBookCommandRequest request, CancellationToken cancellationToken)
        {
            ApiResult<LoanBookCommandResponse> result = new();

            await using var transaction = await _loanRepository.BeginTransactionAsync(cancellationToken);

            try
            {
                #region Validation

                var loan = await _loanRepository.GetAsync(a => a.Id == request.LoanId, cancellationToken);

                if (loan == null)
                {
                    result.IsSuccess = false;
                    result.StatusCode = SharedData.Enumerations.ApiResultStatusCode.ServerError;
                    result.ErrorCode = ApiResultDictionary.Loan.LoanNotFound;
                    result.Message.Add(ApiResultDictionary.LoanResultDictionary[ApiResultDictionary.Loan.LoanNotFound].ToString());

                    return result;
                }

                if (loan.ReturnDate != null)
                {
                    result.IsSuccess = false;
                    result.StatusCode = SharedData.Enumerations.ApiResultStatusCode.ServerError;
                    result.ErrorCode = ApiResultDictionary.General.InvalidRequest;
                    result.Message.Add(ApiResultDictionary.GeneralResultDictionary[ApiResultDictionary.General.InvalidRequest].ToString());

                    return result;
                }

                var relatedBookCopy = await _bookCopyRepository.GetAsync(a => a.Id == loan.BookCopyId, cancellationToken);

                if (relatedBookCopy == null)
                {
                    result.IsSuccess = false;
                    result.StatusCode = SharedData.Enumerations.ApiResultStatusCode.ServerError;
                    result.ErrorCode = ApiResultDictionary.BookCopy.BookCopyNotFound;
                    result.Message.Add(ApiResultDictionary.BookCopyResultDictionary[ApiResultDictionary.BookCopy.BookCopyNotFound].ToString());

                    return result;
                }

                #endregion


                relatedBookCopy.Status = SharedData.Enumerations.BookCopyStatus.Available;

                await _bookCopyRepository.UpdateAsync(relatedBookCopy, cancellationToken);
                await _bookCopyRepository.SaveAsync(cancellationToken);

                loan.ReturnDate = DateTime.Now;

                await _loanRepository.UpdateAsync(loan, cancellationToken);
                await _loanRepository.SaveAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                result.IsSuccess = true;
                result.StatusCode = SharedData.Enumerations.ApiResultStatusCode.Success;
                result.Message.Add(ApiResultDictionary.GeneralResultDictionary[ApiResultDictionary.General.Successful].ToString());

                return result;
            }

            catch
            {
                await transaction.RollbackAsync(cancellationToken);

                result.IsSuccess = false;
                result.StatusCode = SharedData.Enumerations.ApiResultStatusCode.ServerError;
                result.ErrorCode = ApiResultDictionary.General.SaveNotComplete;
                result.Message.Add(ApiResultDictionary.GeneralResultDictionary[ApiResultDictionary.General.SaveNotComplete].ToString());

                return result;
            }
        }
    }
}
