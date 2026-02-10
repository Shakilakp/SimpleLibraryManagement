using LibraryManagement.CommandHandler.Base;
using LibraryManagement.DataTransferObject.Commands.BookCopy;
using LibraryManagement.PersistenceContract.EntityContract;
using LibraryManagement.SharedData.BaseApiResult;
using LibraryManagement.SharedData.Dictionaries;
using LibraryManagement.SharedData.Enumerations;
using MediatR;

namespace LibraryManagement.CommandHandler.BookCopy
{
    public class AddBookCopyCommandRequestHandler : BaseCommandHandler<AddBookCopyCommandRequest, ApiResult>
    {
        private readonly IBookRepository _bookRepository;
        private readonly IBookCopyRepository _bookCopyRepository;
        public AddBookCopyCommandRequestHandler(IBookRepository bookRepository, IBookCopyRepository bookCopyRepository, IMediator mediator) : base(mediator)
        {
            _bookCopyRepository = bookCopyRepository;
            _bookRepository = bookRepository;
        }

        protected override async Task<ApiResult> ExecuteAsync(AddBookCopyCommandRequest request, CancellationToken cancellationToken)
        {
            ApiResult result = new();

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

            #endregion

            string nextBookCopyNumber = await _bookCopyRepository.GetNextBookCopyNumber(book.Id, cancellationToken);

            var bookCopy = new Domain.Entities.BookCopy
            {
                CopyNumber = nextBookCopyNumber,
                Status = BookCopyStatus.Available,
                BookId = book.Id,
            };

            await _bookCopyRepository.AddAsync(bookCopy, cancellationToken);

            if (_bookCopyRepository.Save() > 0)
            {
                result.IsSuccess = true;
                result.StatusCode = SharedData.Enumerations.ApiResultStatusCode.Success;
                result.Message.Add(ApiResultDictionary.GeneralResultDictionary[ApiResultDictionary.General.Successful].ToString());
            }
            else
            {
                result.IsSuccess = false;
                result.StatusCode = SharedData.Enumerations.ApiResultStatusCode.ServerError;
                result.ErrorCode = ApiResultDictionary.General.SaveNotComplete;
                result.Message.Add(ApiResultDictionary.GeneralResultDictionary[ApiResultDictionary.General.SaveNotComplete].ToString());
            }

            return result;
        }
    }
}
