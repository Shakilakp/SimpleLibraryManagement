using LibraryManagement.DataTransferObject.BaseRequest;
using LibraryManagement.SharedData.BaseApiResult;
using MediatR;

namespace LibraryManagement.CommandHandler.Base
{
    public abstract class BaseCommandHandler<TRequest, TResult> : IRequestHandler<TRequest, TResult>
         where TRequest : BaseCommandRequest<TResult> where TResult : ApiResult, new()
    {
        protected readonly IMediator _mediator;

        protected BaseCommandHandler(IMediator mediator)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator), "MediatR is Null");
        }

        public async Task<TResult> Handle(TRequest request, CancellationToken cancellationToken)
        {
            TResult result;
            result = await ExecuteAsync(request, cancellationToken);

            return result;
        }

        protected abstract Task<TResult> ExecuteAsync(TRequest request, CancellationToken cancellationToken);


        #region Private Methods


        #endregion
    }
}
