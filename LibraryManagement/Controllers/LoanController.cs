using LibraryManagement.Api.Controllers.Base;
using LibraryManagement.DataTransferObject.Commands.Loan;
using LibraryManagement.DataTransferObject.Validators.Loan;
using LibraryManagement.SharedData.Enumerations;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoanController : BaseController
    {
        public LoanController(IMediator mediator) : base(mediator) { }

        [HttpPost("LoanBook")]
        public async Task<IActionResult> LoanBook(LoanBookCommandRequest command)
        {
            var validator = new LoanBookCommandRequestValidator();

            var result = validator.Validate(command);

            if (!result.IsValid)
            {
                var errorMessage = result.Errors.Select(a => a.ErrorMessage).ToList();
                return Ok(new SharedData.BaseApiResult.ApiResult<List<string>>(false, ApiResultStatusCode.BadRequest, null, errorMessage));
            }

            return await ExecuteCommandAsync(command);
        }

        [HttpPost("ReturnBook")]
        public async Task<IActionResult> ReturnBook(ReturnBookCommandRequest command)
        {
            var validator = new ReturnBookCommandRequestValidator();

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
