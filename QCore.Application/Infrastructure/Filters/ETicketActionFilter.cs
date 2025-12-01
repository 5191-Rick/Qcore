using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Primitives;
using Microsoft.OpenApi.Models;
using QCore.QM.DAL.Interface;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace QCore.Infrastructure.Filters
{
    public class ETicketActionFilter : ActionFilterAttribute, IOperationFilter
    {
        public readonly string HeaderName = "ETicket-Jwt";
        
        /// <summary>
        /// For allowing header input in swagger, add this filter to swagger gen in Program.cs
        /// </summary>
        /// <param name="operation"></param>
        /// <param name="context"></param>
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var controllerAttributes = context.MethodInfo?.DeclaringType?.GetCustomAttributes(true);
            var methodAttributes = context.MethodInfo?.GetCustomAttributes(true);
            var produceAttributes = (controllerAttributes?? throw new InvalidOperationException())
                .Union(methodAttributes)
                .OfType<ETicketActionEnableSwaggerAttribute>()
                .ToList();
            if (produceAttributes.Count == 0)
            {
                return;
            }

            if (operation.Parameters == null)
                operation.Parameters = new List<OpenApiParameter>();

            operation.Parameters.Add(new OpenApiParameter
            {
                Name = HeaderName,
                In = ParameterLocation.Header,
                Required = true, // set to false if this is optional
            });

        }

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

    public class ETicketActionEnableSwaggerAttribute : Attribute
    {
    }
}
