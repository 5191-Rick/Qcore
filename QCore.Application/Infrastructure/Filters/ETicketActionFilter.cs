using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.Primitives;
using Microsoft.OpenApi.Models;
using QCore.QM.DAL.Interface;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace QCore.Infrastructure.Filters
{
    public class ETicketActionFilter : ActionFilterAttribute
    {
        public const string HeaderName = "ETicket-Jwt";
        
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


            object TicketGuidObj;
            claims.TryGetValue("TicketGuid", out TicketGuidObj);

            if (TicketGuidObj == null)
            {
                context.Result = new ContentResult
                {
                    StatusCode = 400,
                    Content = "Missing Ticket Guid in Payload."
                };
                return;
            }

            Guid ticketGuid =  Guid.Parse((string)TicketGuidObj);

            var queueMgr = context.HttpContext.RequestServices.GetService<IQCoreQueueMgr>();
            var queue = await queueMgr.GetAsync(ticketGuid);

            context.HttpContext.Items.Add("eTicket", queue);

            await next();
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);

        }
    }
}
