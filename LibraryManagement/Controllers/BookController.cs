using LibraryManagement.Api.Controllers.Base;
using LibraryManagement.DataTransferObject.Commands.Book;
using LibraryManagement.DataTransferObject.Queries.Book;
using LibraryManagement.DataTransferObject.Validators.Book;
using LibraryManagement.SharedData.Enumerations;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookController : BaseController
    {
        public BookController(IMediator mediator) : base(mediator) { }

        [HttpGet("GetBooks")]
        public async Task<IActionResult> GetBooks()
        {
            var query = new GetBookQueryRequest();

            return await RunQueryAsync(query);
        }


        [HttpPost("AddBook")]
        public async Task<IActionResult> AddBook(AddBookCommandRequest command)
        {
            var validator = new AddBookCommandRequestValidator();

            var result = validator.Validate(command);

            if (!result.IsValid)
            {
                var errorMessage = result.Errors.Select(a => a.ErrorMessage).ToList();
                return Ok(new SharedData.BaseApiResult.ApiResult<List<string>>(false, ApiResultStatusCode.BadRequest, null, errorMessage));
            }

            return await ExecuteCommandAsync(command);
        }


        [HttpPut("UpdateBook/{bookId}")]
        public async Task<IActionResult> UpdateBook(int bookId, [FromBody] UpdateBookCommandRequest command)
        {
            command.BookId = bookId;

            var validator = new UpdateBookCommandRequestValidator();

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
