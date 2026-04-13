using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.Primitives;
using Microsoft.OpenApi.Models;
using QCore.QM.DAL.Interface;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace QCore.Infrastructure.Filters
{
    public class KioskCodeFilter : ActionFilterAttribute
    {
        public const string HeaderName = "Kiosk-Code";

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            base.OnActionExecuting(context);

            var kioskMgr = context.HttpContext.RequestServices.GetService<IQCoreKioskMgr>();

            StringValues KioskCode;
            var hasHeader = context.HttpContext.Request.Headers.TryGetValue(HeaderName, out KioskCode);

            if (!hasHeader)
            {
                context.Result = new ContentResult
                {
                    StatusCode = 400,
                    Content = "Missing required header."
                };
                return;
            }

            var eKioskCodeStr = KioskCode.ToString();

            var kiosk = await kioskMgr.GetKioskViaCode(eKioskCodeStr);

            if (kiosk == null)
            {
                context.Result = new ContentResult
                {
                    StatusCode = 400,
                    Content = "Invalid Kiosk Code."
                };
                return;
            }

            context.HttpContext.Items.Add("Kiosk", kiosk);

            await next();
        }
    }
}
