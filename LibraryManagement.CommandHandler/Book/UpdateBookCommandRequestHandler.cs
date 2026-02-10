using LibraryManagement.CommandHandler.Base;
using LibraryManagement.DataTransferObject.Commands.Book;
using LibraryManagement.PersistenceContract.EntityContract;
using LibraryManagement.SharedData.BaseApiResult;
using LibraryManagement.SharedData.Dictionaries;
using MediatR;

namespace LibraryManagement.CommandHandler.Book
{
    public class UpdateBookCommandRequestHandler : BaseCommandHandler<UpdateBookCommandRequest, ApiResult>
    {
        private readonly IBookRepository _bookRepository;
        public UpdateBookCommandRequestHandler(IBookRepository bookRepository, IMediator mediator) : base(mediator)
        {
            _bookRepository = bookRepository;
        }

        protected override async Task<ApiResult> ExecuteAsync(UpdateBookCommandRequest request, CancellationToken cancellationToken)
        {
            ApiResult result = new();

            #region Validation

            var existingBook = await _bookRepository.GetAsync(a => a.Id == request.BookId, cancellationToken);

            if (existingBook == null)
            {
                result.IsSuccess = false;
                result.StatusCode = SharedData.Enumerations.ApiResultStatusCode.ServerError;
                result.ErrorCode = ApiResultDictionary.Book.BookNotFound;
                result.Message.Add(ApiResultDictionary.BookResultDictionary[ApiResultDictionary.Book.BookNotFound].ToString());
                return result;
            }

            if (!string.IsNullOrWhiteSpace(request.ISBN))
            {
                var bookWithSameISBN = await _bookRepository.GetAsync(a => a.ISBN == request.ISBN && a.Id != request.BookId, cancellationToken);

                if (bookWithSameISBN != null)
                {
                    result.IsSuccess = false;
                    result.StatusCode = SharedData.Enumerations.ApiResultStatusCode.ServerError;
                    result.ErrorCode = ApiResultDictionary.Book.DuplicateISBN;
                    result.Message.Add(ApiResultDictionary.BookResultDictionary[ApiResultDictionary.Book.DuplicateISBN].ToString());
                    return result;
                }
            }

            #endregion

            existingBook.ISBN = request.ISBN ?? existingBook.ISBN;
            existingBook.Title = request.Title ?? existingBook.Title;
            existingBook.Author = request.Author ?? existingBook.Author;
            existingBook.PublishedYear = request.PublishedYear ?? existingBook.PublishedYear;

            await _bookRepository.UpdateAsync(existingBook, cancellationToken);

            if (_bookRepository.Save() > 0)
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