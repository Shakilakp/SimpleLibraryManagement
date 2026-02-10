using LibraryManagement.Api.Filters;
using LibraryManagement.DataTransferObject.BaseRequest;
using LibraryManagement.SharedData.BaseApiResult;
using LibraryManagement.SharedData.Enumerations;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Api.Controllers.Base
{
    [ApiController]
    [Route("api/v1/[controller]/[action]")]
    [CheckModelStateFilter]
    [ProducesResponseType(typeof(ApiResult), 200)]
    public class BaseController : ControllerBase
    {
        protected readonly IMediator _mediator;

        protected BaseController(IMediator mediator)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        protected async Task<IActionResult> ExecuteCommandAsync<TResult>(BaseCommandRequest<TResult> request)
            where TResult : ApiResult
        {
            var result = await _mediator.Send(request);

            if (result.StatusCode == ApiResultStatusCode.Success)
                return Ok(result);

            return BadRequest(result);
        }

        protected async Task<IActionResult> RunQueryAsync<TResult>(BaseQueryRequest<TResult> request)
            where TResult : ApiResult
        {
            var result = await _mediator.Send(request);

            if (result.StatusCode == ApiResultStatusCode.Success)
                return Ok(result);

            return BadRequest(result);
        }

    }
}

