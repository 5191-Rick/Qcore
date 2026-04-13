using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.Primitives;
using Microsoft.OpenApi.Models;
using QCore.QM.Common;
using QCore.QM.DAL.Interface;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace QCore.Infrastructure.Filters
{
    public class ETicketHasActiveActionFilter : ActionFilterAttribute
    {
        public const string HeaderName = "ETicket-Jwt";
        public const string ResultClaim = "HasActiveTicket";
        
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var jwtTokenMgr = context.HttpContext.RequestServices.GetService<IJwtTokenMgr>();

            StringValues jwtToken;
            var hasHeader = context.HttpContext.Request.Headers.TryGetValue(HeaderName, out jwtToken);

            if (!hasHeader)
            {
                context.HttpContext.Items.Add(ResultClaim, false);
                await next();
                return;
            }

            var jwtString = jwtToken.ToString();
            Guid ticketGuid;
            try
            {
                var claims = await jwtTokenMgr.VerifyJwtTokenAsync(jwtString);
                object TicketGuidObj;
                claims.TryGetValue("TicketGuid", out TicketGuidObj);

                if (TicketGuidObj == null)
                {
                    context.HttpContext.Items.Add(ResultClaim, false);
                    await next();
                    return;
                }

                ticketGuid = Guid.Parse((string)TicketGuidObj);

                var queueMgr = context.HttpContext.RequestServices.GetService<IQCoreQueueMgr>();
                var queue = await queueMgr.GetAsync(ticketGuid);

                if (queue == null || 
                    queue.StatusId == (int)QueueStatusEnum.Missed || queue.StatusId == (int)QueueStatusEnum.Ended)
                {
                    context.HttpContext.Items.Add(ResultClaim, false);
                    await next();
                    return;
                }
            }
            catch (Exception ex)
            {
                context.HttpContext.Items.Add(ResultClaim, false);
                await next();
                return;
            }


            context.HttpContext.Items.Add(ResultClaim, true);

            await next();
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);

        }
    }
}
