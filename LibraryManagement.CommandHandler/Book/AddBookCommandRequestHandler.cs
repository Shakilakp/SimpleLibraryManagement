using LibraryManagement.CommandHandler.Base;
using LibraryManagement.DataTransferObject.Commands.Book;
using LibraryManagement.PersistenceContract.EntityContract;
using LibraryManagement.SharedData.BaseApiResult;
using LibraryManagement.SharedData.Dictionaries;
using MediatR;

namespace LibraryManagement.CommandHandler.Book
{
    public class AddBookCommandRequestHandler : BaseCommandHandler<AddBookCommandRequest, ApiResult>
    {
        private readonly IBookRepository _bookRepository;
        public AddBookCommandRequestHandler(IBookRepository bookRepository, IMediator mediator) : base(mediator)
        {
            _bookRepository = bookRepository;
        }

        protected override async Task<ApiResult> ExecuteAsync(AddBookCommandRequest request, CancellationToken cancellationToken)
        {
            ApiResult result = new();

            #region Validation

            var bookWithSameISBN = await _bookRepository.GetAsync(a => a.ISBN == request.ISBN, cancellationToken);

            if (bookWithSameISBN != null)
            {
                result.IsSuccess = false;
                result.StatusCode = SharedData.Enumerations.ApiResultStatusCode.ServerError;
                result.ErrorCode = ApiResultDictionary.Book.DuplicateISBN;
                result.Message.Add(ApiResultDictionary.BookResultDictionary[ApiResultDictionary.Book.DuplicateISBN].ToString());

                return result;
            }

            #endregion

            var book = new Domain.Entities.Book
            {
                ISBN = request.ISBN,
                Title = request.Title,
                Author = request.Author,
                PublishedYear = request.PublishedYear,
            };

            await _bookRepository.AddAsync(book, cancellationToken);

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
