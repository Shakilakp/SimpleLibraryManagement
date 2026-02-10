using LibraryManagement.DataTransferObject.BaseRequest;
using LibraryManagement.DataTransferObject.Dtos.BookCopy;
using LibraryManagement.SharedData.BaseApiResult;

namespace LibraryManagement.DataTransferObject.Commands.Loan
{
    public class LoanBookCommandRequest : BaseCommandRequest<ApiResult<LoanBookCommandResponse>>
    {
        public int BookId { get; set; }
        public string UserName { get; set; }
    }
}
