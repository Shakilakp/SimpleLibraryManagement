using LibraryManagement.DataTransferObject.BaseRequest;
using LibraryManagement.DataTransferObject.Dtos.BookCopy;
using LibraryManagement.SharedData.BaseApiResult;

namespace LibraryManagement.DataTransferObject.Queries.BookCopy
{
    public class GetBookCopiesQueryRequest : BaseQueryRequest<ApiResult<List<BookCopyDto>>>
    {
        public GetBookCopiesQueryRequest(int bookId)
        {
            BookId = bookId;
        }
        public int BookId { get; set; }
    }
}
