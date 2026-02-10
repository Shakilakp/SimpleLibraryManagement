using LibraryManagement.DataTransferObject.BaseRequest;
using LibraryManagement.SharedData.BaseApiResult;

namespace LibraryManagement.DataTransferObject.Commands.Loan
{
    public class ReturnBookCommandRequest : BaseCommandRequest<ApiResult>
    {
        public int LoanId { get; set; }
    }
}
