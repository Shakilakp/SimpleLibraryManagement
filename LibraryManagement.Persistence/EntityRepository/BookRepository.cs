using LibraryManagement.Domain.Entities;
using LibraryManagement.Persistence.BaseRepository;
using LibraryManagement.Persistence.Contexts;
using LibraryManagement.PersistenceContract.EntityContract;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Persistence.EntityRepository
{
    public class BookRepository : GenericRepository<Book>, IBookRepository
    {
        private readonly ApplicationDbContext _context;
        public BookRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
            _context = dbContext;
        }

        public async Task<List<Book>> GetBooksList(CancellationToken cancellationToken)
        {
            return await _context.Set<Book>()
                                 .Include(a => a.BookCopies)
                                 .ToListAsync();
        }
    }
}
