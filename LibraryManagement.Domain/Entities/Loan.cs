using LibraryManagement.Domain.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagement.Domain.Entities
{
    public class Loan : BaseEntity
    {
        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string UserName { get; set; }

        public int BookCopyId { get; set; }

        [ForeignKey("BookCopyId")]
        public BookCopy BookCopy { get; set; }
    }
}
