using LibraryManagement.Domain.Entities;
using LibraryManagement.Persistence.BaseRepository;
using LibraryManagement.Persistence.Contexts;
using LibraryManagement.PersistenceContract.EntityContract;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Persistence.EntityRepository
{
    public class BookCopyRepository : GenericRepository<BookCopy>, IBookCopyRepository
    {
        private readonly ApplicationDbContext _context;
        public BookCopyRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
            _context = dbContext;
        }

        public async Task<string> GetNextBookCopyNumber(int bookId, CancellationToken cancellationToken)
        {
            string prefix = bookId.ToString();

            var lastCode = await _context.Set<BookCopy>()
                .Where(a => a.BookId == bookId && a.CopyNumber.StartsWith(prefix))
                .Select(a => a.CopyNumber.Substring(prefix.Length))
                .Select(a => Convert.ToInt32(a))
                .OrderByDescending(code => code)
                .FirstOrDefaultAsync(cancellationToken);

            int nextCode = lastCode + 1;

            return String.Concat(prefix, nextCode.ToString("D3"));
        }
    }
}
