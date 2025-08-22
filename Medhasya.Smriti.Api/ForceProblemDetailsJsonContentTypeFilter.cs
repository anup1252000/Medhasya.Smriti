using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Medhasya.Smriti.Api;

/// <summary>
/// Forces ProblemDetails responses to always use application/json content type.
/// </summary>
public class ForceProblemDetailsJsonContentTypeFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context) { }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        if (context.Result is ObjectResult objectResult && objectResult.Value is ProblemDetails)
        {
            context.HttpContext.Response.ContentType = "application/json";
        }
    }
}
