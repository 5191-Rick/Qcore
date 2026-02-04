using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.Primitives;
using Microsoft.OpenApi.Models;
using QCore.QM.DAL.Interface;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace QCore.Infrastructure.Filters
{
    public class ManageAppointmentActionFilter : ActionFilterAttribute
    {
        public const string HeaderName = "Manage-Appointment-Jwt";
        public const string ManageAppointmentContactClaimName = "ClientContact";
        public const string ManageAppointmentContactResultName = "ClientContactInternational";
        
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var jwtTokenMgr = context.HttpContext.RequestServices.GetService<IJwtTokenMgr>();

            StringValues jwtToken;
            var hasHeader = context.HttpContext.Request.Headers.TryGetValue(HeaderName, out jwtToken);

            if (!hasHeader)
            {
                context.Result = new ContentResult
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Content = "Missing required header."
                };
                return;
            }

            var jwtString = jwtToken.ToString();
            var claims = await jwtTokenMgr.VerifyJwtTokenAsync(jwtString);


            object manageAppointmentContactObj;
            claims.TryGetValue(ManageAppointmentContactClaimName, out manageAppointmentContactObj);

            if (manageAppointmentContactObj == null)
            {
                context.Result = new ContentResult
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Content = "Missing Register Appointment Guid in Payload."
                };
                return;
            }

            String manageAppointmentContactStr = manageAppointmentContactObj as String;

            context.HttpContext.Items.Add(ManageAppointmentContactResultName, manageAppointmentContactStr);

            await next();
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);
        }
    }
}
