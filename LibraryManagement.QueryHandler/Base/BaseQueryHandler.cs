using LibraryManagement.DataTransferObject.BaseRequest;
using LibraryManagement.SharedData.BaseApiResult;
using MediatR;

namespace LibraryManagement.QueryHandler.Base
{
    public abstract class BaseQueryHandler<TRequest, TResult> : IRequestHandler<TRequest, TResult>
           where TRequest : BaseQueryRequest<TResult> where TResult : ApiResult, new()
    {
        protected readonly IMediator _mediator;

        protected BaseQueryHandler(IMediator mediator)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator), "MediatR is Null");
        }

        public async Task<TResult> Handle(TRequest request, CancellationToken cancellationToken)
        {
            TResult result;
            result = await RunAsync(request, cancellationToken);

            return result;
        }
        protected abstract Task<TResult> RunAsync(TRequest request, CancellationToken cancellationToken);

    }
}
