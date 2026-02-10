using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Api.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class CheckModelStateFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {

            CheckModelStateValidation(context);
            base.OnActionExecuting(context);
        }

        public override void OnResultExecuting(ResultExecutingContext context)
        {
            CheckModelStateValidation(context);
            base.OnResultExecuting(context);
        }
        private static void CheckModelStateValidation(ActionContext context)
        {
            List<string> errors = context.ModelState.SelectMany(x => x.Value.Errors).Select(x => !string.IsNullOrWhiteSpace(x.ErrorMessage) ?
            x.ErrorMessage : !string.IsNullOrWhiteSpace(x.Exception.Message) ? " Exception: " + x.Exception.Message : string.Empty).ToList();
            errors.Insert(0, "درخواست ارسالی مطابق شماتیک api نمیباشد .");
            if (!context.ModelState.IsValid)
                throw new ValidationException(string.Join("_", errors));
        }
    }
}
