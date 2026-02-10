using LibraryManagement.DataTransferObject.BaseRequest;
using LibraryManagement.SharedData.BaseApiResult;

namespace LibraryManagement.DataTransferObject.Queries.Book
{
    public class GetBookQueryRequest : BaseQueryRequest<ApiResult<List<GetBookQueryResponse>>>
    {
        public GetBookQueryRequest() { }
    }
}
