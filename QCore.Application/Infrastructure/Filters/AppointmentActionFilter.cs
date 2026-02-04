using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.Primitives;
using Microsoft.OpenApi.Models;
using QCore.QM.DAL.Interface;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace QCore.Infrastructure.Filters
{
    public class AppointmentActionFilter : ActionFilterAttribute
    {
        public const string HeaderName = "Appointment-Jwt";
        public const string AppointmentIdClaimName = "AppointmentGuid";
        public const string AppointmentResultName = "Appointment";
        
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


            object appointmentIdObj;
            claims.TryGetValue(AppointmentIdClaimName, out appointmentIdObj);

            if (appointmentIdObj == null)
            {
                context.Result = new ContentResult
                {
                    StatusCode = 400,
                    Content = "Missing Appt Id in Payload."
                };
                return;
            }

            int apptId = int.Parse(appointmentIdObj as String);

            var apptMgr = context.HttpContext.RequestServices.GetService<IQCoreAppointmentMgr>();
            var appt = await apptMgr.GetAsync(apptId);

            if (appt == null)
            {
                context.Result = new ContentResult
                {
                    StatusCode = StatusCodes.Status410Gone,
                    Content = "Resource does not exist or has already expired."
                };
                return;
            }
            
            context.HttpContext.Items.Add(AppointmentResultName, appt);

            await next();
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);

        }
    }
}
