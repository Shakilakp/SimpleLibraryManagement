using LibraryManagement.CommandHandler.Base;
using LibraryManagement.DataTransferObject.Commands.Loan;
using LibraryManagement.PersistenceContract.EntityContract;
using LibraryManagement.SharedData.BaseApiResult;
using LibraryManagement.SharedData.Dictionaries;
using MediatR;

namespace LibraryManagement.CommandHandler.Loan
{
    public class LoanBookCommandRequestHandler : BaseCommandHandler<LoanBookCommandRequest, ApiResult<LoanBookCommandResponse>>
    {
        private readonly IBookCopyRepository _bookCopyRepository;
        private readonly IBookRepository _bookRepository;
        private readonly ILoanRepository _loanRepository;
        public LoanBookCommandRequestHandler(IBookCopyRepository bookCopyRepository, IBookRepository bookRepository, ILoanRepository loanRepository, IMediator mediator) : base(mediator)
        {
            _bookCopyRepository = bookCopyRepository;
            _bookRepository = bookRepository;
            _loanRepository = loanRepository;
        }

        protected override async Task<ApiResult<LoanBookCommandResponse>> ExecuteAsync(LoanBookCommandRequest request, CancellationToken cancellationToken)
        {
            ApiResult<LoanBookCommandResponse> result = new();

            await using var transaction = await _loanRepository.BeginTransactionAsync(cancellationToken);

            try
            {
                #region Validation

                var book = await _bookRepository.GetAsync(a => a.Id == request.BookId, cancellationToken);

                if (book == null)
                {
                    result.IsSuccess = false;
                    result.StatusCode = SharedData.Enumerations.ApiResultStatusCode.ServerError;
                    result.ErrorCode = ApiResultDictionary.Book.BookNotFound;
                    result.Message.Add(ApiResultDictionary.BookResultDictionary[ApiResultDictionary.Book.BookNotFound].ToString());

                    return result;
                }

                var availableBookCopies = await _bookCopyRepository.GetAllAsync(a => a.BookId == book.Id && a.Status == SharedData.Enumerations.BookCopyStatus.Available, cancellationToken);

                if (!availableBookCopies.Any())
                {
                    result.IsSuccess = false;
                    result.StatusCode = SharedData.Enumerations.ApiResultStatusCode.ServerError;
                    result.ErrorCode = ApiResultDictionary.BookCopy.AvailableBookCopyNotFound;
                    result.Message.Add(ApiResultDictionary.BookCopyResultDictionary[ApiResultDictionary.BookCopy.AvailableBookCopyNotFound].ToString());

                    return result;
                }

                #endregion

                var loanedBookCopy = availableBookCopies.FirstOrDefault();

                loanedBookCopy.Status = SharedData.Enumerations.BookCopyStatus.Borrowed;

                await _bookCopyRepository.UpdateAsync(loanedBookCopy, cancellationToken);
                await _bookCopyRepository.SaveAsync(cancellationToken);

                var loan = new Domain.Entities.Loan
                {
                    LoanDate = DateTime.Now,
                    BookCopyId = loanedBookCopy.Id,
                    UserName = request.UserName,
                };

                await _loanRepository.AddAsync(loan, cancellationToken);
                await _loanRepository.SaveAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                result.Data = new LoanBookCommandResponse
                {
                    BookCopyId = loanedBookCopy.Id,
                    BookCopyNumber = loanedBookCopy.CopyNumber,
                };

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
