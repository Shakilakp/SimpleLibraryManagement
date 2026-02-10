using LibraryManagement.Domain.Entities;
using LibraryManagement.PersistenceContract.BaseContract;

namespace LibraryManagement.PersistenceContract.EntityContract
{
    public interface IBookRepository : IGenericRepository<Book>
    {
        public Task<List<Book>> GetBooksList(CancellationToken cancellationToken);
    }
}
