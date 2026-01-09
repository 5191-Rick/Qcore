using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Primitives;
using Microsoft.OpenApi.Models;
using QCore.QM.DAL.Interface;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace QCore.Infrastructure.Filters
{
    public class RegisterAppointmentActionFilter : ActionFilterAttribute, IOperationFilter
    {
        public readonly string HeaderName = "Register-Appointment-Jwt";
        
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
                .OfType<RegisterAppointmentActionEnableSwaggerAttribute>()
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
                    StatusCode = StatusCodes.Status400BadRequest,
                    Content = "Missing required header."
                };
                return;
            }

            var jwtString = jwtToken.ToString();
            var claims = await jwtTokenMgr.VerifyJwtTokenAsync(jwtString);


            object registerAppointmentGuidObj;
            claims.TryGetValue(RegisterAppointmentGuidClaimName(), out registerAppointmentGuidObj);

            if (registerAppointmentGuidObj == null)
            {
                context.Result = new ContentResult
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Content = "Missing Register Appointment Guid in Payload."
                };
                return;
            }

            Guid preappointmentGuid = Guid.Parse(registerAppointmentGuidObj as String);

            /*
            var preApptMgr = context.HttpContext.RequestServices.GetService<IQCorePreAppointmentMgr>();
            var preAppt = await preApptMgr.GetPreappointmentAsync(preappointmentGuid);

            if (preAppt == null)
            {
                context.Result = new ContentResult
                {
                    StatusCode = StatusCodes.Status410Gone,
                    Content = "Resource does not exist or has already expired."
                };
                return;
            }
            
            context.HttpContext.Items.Add("preappointment", preAppt);
            */
            context.HttpContext.Items.Add(RegisterAppointmentResultName(), null);
            context.HttpContext.Items.Add("RegisterAppointmentGuid", preappointmentGuid);

            await next();
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);

        }

        public static string RegisterAppointmentGuidClaimName()
        {
            return "RegisterAppointmentGuid";
        }

        public static string RegisterAppointmentResultName()
        {
            return "RegisterAppointment";
        }
    }

    public class RegisterAppointmentActionEnableSwaggerAttribute : Attribute
    {
    }
}
