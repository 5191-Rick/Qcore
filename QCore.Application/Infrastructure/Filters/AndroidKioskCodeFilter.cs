using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.Primitives;
using Microsoft.OpenApi.Models;
using QCore.QM.DAL.Interface;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace QCore.Infrastructure.Filters
{
    public class AndroidKioskCodeFilter : ActionFilterAttribute
    {
        public const string HeaderName = "Android-Kiosk-Code";

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            base.OnActionExecuting(context);

            var kioskMgr = context.HttpContext.RequestServices.GetService<IQCoreKioskMgr>();

            StringValues aKioskCode;
            var hasHeader = context.HttpContext.Request.Headers.TryGetValue(HeaderName, out aKioskCode);

            if (!hasHeader)
            {
                context.Result = new ContentResult
                {
                    StatusCode = 400,
                    Content = "Missing required header."
                };
                return;
            }

            var aKioskCodeStr = aKioskCode.ToString();

            var kiosk = await kioskMgr.GetKioskViaCode(aKioskCodeStr);

            if (kiosk == null)
            {
                context.Result = new ContentResult
                {
                    StatusCode = 400,
                    Content = "Invalid Android Kiosk Code."
                };
                return;
            }

            context.HttpContext.Items.Add("AndroidKiosk", kiosk);

            await next();
        }

    }
}
