using LibraryManagement.Domain.Entities;
using LibraryManagement.Persistence.BaseRepository;
using LibraryManagement.Persistence.Contexts;
using LibraryManagement.PersistenceContract.EntityContract;

namespace LibraryManagement.Persistence.EntityRepository
{
    public class LoanRepository : GenericRepository<Loan>, ILoanRepository
    {
        private readonly ApplicationDbContext _context;
        public LoanRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
            _context = dbContext;
        }
    }
}
