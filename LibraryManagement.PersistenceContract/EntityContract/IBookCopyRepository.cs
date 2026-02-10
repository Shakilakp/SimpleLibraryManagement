using LibraryManagement.Domain.Entities;
using LibraryManagement.PersistenceContract.BaseContract;

namespace LibraryManagement.PersistenceContract.EntityContract
{
    public interface IBookCopyRepository : IGenericRepository<BookCopy>
    {
        public Task<string> GetNextBookCopyNumber(int bookId, CancellationToken cancellationToken);
    }
}
