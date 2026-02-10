using LibraryManagement.DataTransferObject.Dtos.BookCopy;
using LibraryManagement.DataTransferObject.Queries.BookCopy;
using LibraryManagement.PersistenceContract.EntityContract;
using LibraryManagement.QueryHandler.Base;
using LibraryManagement.SharedData.BaseApiResult;
using LibraryManagement.SharedData.Dictionaries;
using MediatR;

namespace LibraryManagement.QueryHandler.BookCopy
{
    public class GetBookCopyQueryRequestHandler : BaseQueryHandler<GetBookCopiesQueryRequest, ApiResult<List<BookCopyDto>>>
    {
        private readonly IBookRepository _bookRepository;
        private readonly IBookCopyRepository _bookCopyRepository;
        public GetBookCopyQueryRequestHandler(IBookRepository bookRepository, IBookCopyRepository bookCopyRepository, IMediator mediator) : base(mediator)
        {
            _bookCopyRepository = bookCopyRepository;
            _bookRepository = bookRepository;
        }

        protected override async Task<ApiResult<List<BookCopyDto>>> RunAsync(GetBookCopiesQueryRequest request, CancellationToken cancellationToken)
        {
            ApiResult<List<BookCopyDto>> result = new();

            var relatedBook = await _bookRepository.GetAsync(a => a.Id == request.BookId, cancellationToken);

            if (relatedBook == null)
            {
                result.IsSuccess = true;
                result.StatusCode = SharedData.Enumerations.ApiResultStatusCode.Success;
                result.ErrorCode = ApiResultDictionary.Book.BookNotFound;
                result.Message.Add(ApiResultDictionary.BookResultDictionary[ApiResultDictionary.Book.BookNotFound].ToString());

                return result;
            }

            var bookCopies = await _bookCopyRepository.GetAllAsync(a => a.BookId == relatedBook.Id, cancellationToken);

            if (bookCopies == null || bookCopies.Count() == 0)
            {
                result.IsSuccess = true;
                result.StatusCode = SharedData.Enumerations.ApiResultStatusCode.Success;
                result.ErrorCode = ApiResultDictionary.BookCopy.BookCopyNotFound;
                result.Message.Add(ApiResultDictionary.BookCopyResultDictionary[ApiResultDictionary.BookCopy.BookCopyNotFound].ToString());

                return result;
            }

            result.Data = bookCopies.Select(f => new BookCopyDto
            {
                Id = f.Id,
                CopyNumber = f.CopyNumber,
                Status = f.Status,
                BookId = f.BookId,
            }).ToList();


            result.IsSuccess = true;
            result.StatusCode = SharedData.Enumerations.ApiResultStatusCode.Success;
            result.Message.Add(ApiResultDictionary.GeneralResultDictionary[ApiResultDictionary.General.Successful].ToString());

            return result;
        }
    }
}
