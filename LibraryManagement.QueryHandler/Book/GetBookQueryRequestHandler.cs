using LibraryManagement.DataTransferObject.Dtos.BookCopy;
using LibraryManagement.DataTransferObject.Queries.Book;
using LibraryManagement.PersistenceContract.EntityContract;
using LibraryManagement.QueryHandler.Base;
using LibraryManagement.SharedData.BaseApiResult;
using LibraryManagement.SharedData.Dictionaries;
using MediatR;

namespace LibraryManagement.QueryHandler.Book
{
    public class GetBookQueryRequestHandler : BaseQueryHandler<GetBookQueryRequest, ApiResult<List<GetBookQueryResponse>>>
    {
        private readonly IBookRepository _bookRepository;
        public GetBookQueryRequestHandler(IBookRepository bookRepository, IMediator mediator) : base(mediator)
        {
            _bookRepository = bookRepository;
        }

        protected override async Task<ApiResult<List<GetBookQueryResponse>>> RunAsync(GetBookQueryRequest request, CancellationToken cancellationToken)
        {
            ApiResult<List<GetBookQueryResponse>> result = new();

            var books = await _bookRepository.GetBooksList(cancellationToken);

            if (books == null || books.Count() == 0)
            {
                result.IsSuccess = true;
                result.StatusCode = SharedData.Enumerations.ApiResultStatusCode.Success;
                result.ErrorCode = ApiResultDictionary.Book.BookNotFound;
                result.Message.Add(ApiResultDictionary.BookResultDictionary[ApiResultDictionary.Book.BookNotFound].ToString());

                return result;
            }

            result.Data = books.Select(f => new GetBookQueryResponse
            {
                Id = f.Id,
                ISBN = f.ISBN,
                Title = f.Title,
                Author = f.Author,
                PublishedYear = f.PublishedYear,
                Copies = f.BookCopies.Select(g => new BookCopyDto
                {
                    Id = g.Id,
                    CopyNumber = g.CopyNumber,
                    Status = g.Status,
                }).ToList()
            }).ToList();


            result.IsSuccess = true;
            result.StatusCode = SharedData.Enumerations.ApiResultStatusCode.Success;
            result.Message.Add(ApiResultDictionary.GeneralResultDictionary[ApiResultDictionary.General.Successful].ToString());

            return result;
        }
    }
}
