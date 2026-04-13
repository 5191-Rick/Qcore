using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.Primitives;
using Microsoft.OpenApi.Models;
using QCore.QM.DAL.Interface;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace QCore.Infrastructure.Filters
{
    public class DisplayActionFilter : ActionFilterAttribute
    {
        public const string HeaderName = "Display-Jwt";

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


            object displayGuidObj;
            claims.TryGetValue("DisplayGuid", out displayGuidObj);

            if (displayGuidObj == null)
            {
                context.Result = new ContentResult
                {
                    StatusCode = 400,
                    Content = "Missing Kiosk Id in Payload."
                };
                return;
            }

            Guid displayGuid = Guid.Parse(displayGuidObj as String);

            var displayMgr = context.HttpContext.RequestServices.GetService<IQCoreDisplayMgr>();
            var display = await displayMgr.GetAsync(displayGuid);

            context.HttpContext.Items.Add("display", display);

            await next();

            //context.HttpContext.Items.Add("eKioskCode", eKioskCodeStr);
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);

        }
    }

}
