using LibraryManagement.Domain.Base;

namespace LibraryManagement.Domain.Entities
{
    public class Book : BaseEntity
    {
        public string ISBN { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int PublishedYear { get; set; }

        public ICollection<BookCopy> BookCopies { get; set; }
    }
}
