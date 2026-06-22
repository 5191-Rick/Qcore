using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.Primitives;
using Microsoft.OpenApi.Models;
using QCore.QM.DAL.Interface;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace QCore.Infrastructure.Filters
{
    public class AndroidKioskActionFilter : ActionFilterAttribute
    {
        public const string HeaderName = "Android-Kiosk-Jwt";

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var jwtTokenMgr = context.HttpContext.RequestServices.GetService<IJwtTokenMgr>();

            StringValues jwtToken;
            var hasHeader = context.HttpContext.Request.Headers.TryGetValue(HeaderName, out jwtToken);

            if (!hasHeader)
            {
                context.Result = new ContentResult
                {
                    StatusCode = 400,
                    Content = "Missing required header."
                };
                return;
            }

            var jwtString = jwtToken.ToString();
            var claims = await jwtTokenMgr.VerifyJwtTokenAsync(jwtString);


            object kioskIdObj;
            claims.TryGetValue("KioskId", out kioskIdObj);

            if (kioskIdObj == null)
            {
                context.Result = new ContentResult
                {
                    StatusCode = 400,
                    Content = "Missing Kiosk Id in Payload."
                };
                return;
            }

            int kioskId = int.Parse(kioskIdObj as String);

            var kioskMgr = context.HttpContext.RequestServices.GetService<IQCoreKioskMgr>();
            var kiosk = await kioskMgr.GetAsync(kioskId);

            context.HttpContext.Items.Add("AndroidKiosk", kiosk);

            await next();

            //context.HttpContext.Items.Add("eKioskCode", eKioskCodeStr);
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);

        }
    }
}
