using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.Primitives;
using Microsoft.OpenApi.Models;
using QCore.QM.DAL.Interface;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace QCore.Infrastructure.Filters
{
    public class EKioskCodeFilter : ActionFilterAttribute
    {
        public const string HeaderName = "EKiosk-Code";

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            base.OnActionExecuting(context);

            var kioskMgr = context.HttpContext.RequestServices.GetService<IQCoreKioskMgr>();

            StringValues eKioskCode;
            var hasHeader = context.HttpContext.Request.Headers.TryGetValue(HeaderName, out eKioskCode);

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

            var kiosk = await kioskMgr.GetEKioskViaCode(eKioskCodeStr);

            if(kiosk == null) 
            {
                context.Result = new ContentResult
                {
                    StatusCode = 400,
                    Content = "Invalid EKiosk Code."
                };
                return;
            }

            context.HttpContext.Items.Add("eKiosk", kiosk);

            await next();
        }
    }
}
