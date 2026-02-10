using LibraryManagement.DataTransferObject.Dtos.BookCopy;
using LibraryManagement.SharedData.BaseApiResult;

namespace LibraryManagement.DataTransferObject.Queries.Book
{
    public class GetBookQueryResponse
    {
        public int Id { get; set; }
        public string ISBN { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int PublishedYear { get; set; }

        public List<BookCopyDto> Copies { get; set; }
    }
}
