using LibraryManagement.Domain.Base;
using LibraryManagement.SharedData.Enumerations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagement.Domain.Entities
{
    public class BookCopy : BaseEntity
    {
        public string CopyNumber { get; set; }
        public BookCopyStatus Status { get; set; }

        public int BookId { get; set; }

        [ForeignKey("BookId")]
        public Book Book { get; set; }
    }
}
