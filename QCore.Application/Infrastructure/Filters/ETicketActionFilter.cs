using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Primitives;

namespace QCore.Infrastructure.Filters
{
    public class ETicketActionFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);

            StringValues eTicketGuidValue;
            var hasHeader = context.HttpContext.Request.Headers.TryGetValue("ETicket-Guid", out eTicketGuidValue);

            if (!hasHeader)
            {
                context.Result = new ContentResult
                {
                    StatusCode = 400,
                    Content = "Missing required header."
                };
                return;
            }

            Guid queueGuid;
            if(!Guid.TryParse(eTicketGuidValue.ToString(), out queueGuid))
            {
                context.Result = new ContentResult
                {
                    StatusCode = 400,
                    Content = "Invalid guid in header."
                };
                return;
            }

            context.HttpContext.Items.Add("eTicketGuid", queueGuid);
        }

        public override void OnActionExecuted(ActionExecutedContext context)
        {
            base.OnActionExecuted(context);
        }
    }
}
