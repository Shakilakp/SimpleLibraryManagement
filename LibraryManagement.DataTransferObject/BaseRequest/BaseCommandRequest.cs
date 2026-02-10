using LibraryManagement.SharedData.BaseApiResult;
using MediatR;

namespace LibraryManagement.DataTransferObject.BaseRequest
{
    public abstract class BaseCommandRequest<TResult> : IRequest<TResult> where TResult : ApiResult
    {
    }
}
