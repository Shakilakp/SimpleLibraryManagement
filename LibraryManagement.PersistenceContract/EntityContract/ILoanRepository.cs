using LibraryManagement.Domain.Entities;
using LibraryManagement.PersistenceContract.BaseContract;

namespace LibraryManagement.PersistenceContract.EntityContract
{
    public interface ILoanRepository : IGenericRepository<Loan>
    {
    }
}
