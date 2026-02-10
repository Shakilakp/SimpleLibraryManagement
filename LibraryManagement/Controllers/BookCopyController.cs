using LibraryManagement.Api.Controllers.Base;
using LibraryManagement.DataTransferObject.Commands.BookCopy;
using LibraryManagement.DataTransferObject.Queries.BookCopy;
using LibraryManagement.DataTransferObject.Validators.BookCopy;
using LibraryManagement.SharedData.Enumerations;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookCopyController : BaseController
    {
        public BookCopyController(IMediator mediator) : base(mediator) { }

        [HttpGet("GetBookCopiesByBookId")]
        public async Task<IActionResult> GetBookCopiesByBookId([FromQuery] int bookId)
        {
            var query = new GetBookCopiesQueryRequest(bookId);

            var validator = new GetBookCopiesQueryRequestValidator();

            var result = validator.Validate(query);

            if (!result.IsValid)
            {
                var errorMessage = result.Errors.Select(a => a.ErrorMessage).ToList();
                return Ok(new SharedData.BaseApiResult.ApiResult<List<string>>(false, ApiResultStatusCode.BadRequest, null, errorMessage));
            }

            return await RunQueryAsync(query);
        }


        [HttpPost("AddBookCopy")]
        public async Task<IActionResult> AddBookCopy(AddBookCopyCommandRequest command)
        {
            var validator = new AddBookCopyCommandRequestValidator();

            var result = validator.Validate(command);

            if (!result.IsValid)
            {
                var errorMessage = result.Errors.Select(a => a.ErrorMessage).ToList();
                return Ok(new SharedData.BaseApiResult.ApiResult<List<string>>(false, ApiResultStatusCode.BadRequest, null, errorMessage));
            }

            return await ExecuteCommandAsync(command);
        }
    }
}
