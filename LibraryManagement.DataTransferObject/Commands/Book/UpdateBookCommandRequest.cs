using LibraryManagement.DataTransferObject.BaseRequest;
using LibraryManagement.SharedData.BaseApiResult;

namespace LibraryManagement.DataTransferObject.Commands.Book
{
    public class UpdateBookCommandRequest : BaseCommandRequest<ApiResult>
    {
        public int BookId { get; set; }
        public string? ISBN { get; set; }
        public string? Title { get; set; }
        public string? Author { get; set; }
        public int? PublishedYear { get; set; }
    }
}
