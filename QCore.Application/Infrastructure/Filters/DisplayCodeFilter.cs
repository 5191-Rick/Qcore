using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.Primitives;
using Microsoft.OpenApi.Models;
using QCore.QM.DAL.Interface;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace QCore.Infrastructure.Filters
{
    public class DisplayCodeFilter : ActionFilterAttribute
    {
        public const string HeaderName = "Display-Code";

        public override async Task OnActionExecutionAsync(
            ActionExecutingContext context,
            ActionExecutionDelegate next)
        {
            var displayMgr = context.HttpContext.RequestServices
                .GetRequiredService<IQCoreDisplayMgr>();

            if (!context.HttpContext.Request.Headers.TryGetValue(HeaderName, out StringValues displayCode))
            {
                context.Result = new ContentResult
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Content = "Missing required header."
                };
                return;
            }

            var display = await displayMgr.GetDisplayViaCode(displayCode.ToString());

            if (display == null)
            {
                context.Result = new ContentResult
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Content = "Invalid Display Code."
                };
                return;
            }

            if (display.IsDeleted)
            {
                context.Result = new ContentResult
                {
                    StatusCode = StatusCodes.Status410Gone,
                    Content = "This Display is no longer active."
                };
                return;
            }

            context.HttpContext.Items.Add("display", display);
            await next();
        }
    }
}
