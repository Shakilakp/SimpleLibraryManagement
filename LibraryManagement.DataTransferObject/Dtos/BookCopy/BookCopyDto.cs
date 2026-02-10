using LibraryManagement.SharedData.Enumerations;

namespace LibraryManagement.DataTransferObject.Dtos.BookCopy
{
    public class BookCopyDto
    {
        public int Id { get; set; }
        public string CopyNumber { get; set; }
        public BookCopyStatus Status { get; set; }
        public int? BookId { get; set; }
    }
}
