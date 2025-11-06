using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Primitives;

namespace QCore.Infrastructure.Filters
{
    public class EKioskActionFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);

            StringValues eKioskCode;
            var hasHeader = context.HttpContext.Request.Headers.TryGetValue("EKiosk-Code", out eKioskCode);

            if (!hasHeader)
            {
                context.Result = new ContentResult
                {
                    StatusCode = 400,
                    Content = "Missing required header."
                };
                return;
            }

            var eKioskCodeStr = eKioskCode.ToString();
            context.HttpContext.Items.Add("eKioskCode", eKioskCodeStr);
        }

        public override void OnActionExecuted(ActionExecutedContext context)
        {
            base.OnActionExecuted(context);
        }
    }
}
