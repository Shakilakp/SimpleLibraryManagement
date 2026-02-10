using LibraryManagement.DataTransferObject.BaseRequest;
using LibraryManagement.SharedData.BaseApiResult;

namespace LibraryManagement.DataTransferObject.Commands.BookCopy
{
    public class AddBookCopyCommandRequest : BaseCommandRequest<ApiResult>
    {
        public int BookId { get; set; }
    }
}
