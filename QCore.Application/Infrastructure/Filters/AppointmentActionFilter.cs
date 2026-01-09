using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Primitives;
using Microsoft.OpenApi.Models;
using QCore.QM.DAL.Interface;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace QCore.Infrastructure.Filters
{
    public class AppointmentActionFilter : ActionFilterAttribute, IOperationFilter
    {
        public readonly string HeaderName = "Appointment-Jwt";
        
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
                .OfType<AppointmentActionEnableSwaggerAttribute>()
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


            object appointmentIdObj;
            claims.TryGetValue(AppointmentIdClaimName(), out appointmentIdObj);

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

            /*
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
            
            context.HttpContext.Items.Add("appointment", appt);
            */

            context.HttpContext.Items.Add(AppointmentResultName(), null);

            await next();
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);

        }

        public static string AppointmentIdClaimName()
        {
            return "AppointmentGuid";
        }

        public static string AppointmentResultName()
        {
            return "Appointment";
        }
    }

    public class AppointmentActionEnableSwaggerAttribute : Attribute
    {
    }
}
