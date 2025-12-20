using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Primitives;
using Microsoft.OpenApi.Models;
using QCore.QM.DAL.Interface;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace QCore.Infrastructure.Filters
{
    public class EKioskCodeFilter : ActionFilterAttribute, IOperationFilter
    {
        public readonly string HeaderName = "EKiosk-Code";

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
                .OfType<EKioskCodeEnableSwaggerAttribute>()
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
            base.OnActionExecuting(context);

            var kioskMgr = context.HttpContext.RequestServices.GetService<IQCoreKioskMgr>();

            StringValues eKioskCode;
            var hasHeader = context.HttpContext.Request.Headers.TryGetValue(HeaderName, out eKioskCode);

            if (!hasHeader)
            {
                context.Result = new ContentResult
                {
                    StatusCode = 400,
                    Content = "Missing required header."
                };
                return;
            }

            var eKioskCodeStr = eKioskCode.ToString();

            var kiosk = await kioskMgr.GetEKioskViaCode(eKioskCodeStr);

            if(kiosk == null) 
            {
                context.Result = new ContentResult
                {
                    StatusCode = 400,
                    Content = "Invalid EKiosk Code."
                };
                return;
            }

            if (kiosk.IsDeleted)
            {
                context.Result = new ContentResult
                {
                    StatusCode = StatusCodes.Status410Gone,
                    Content = "This EKiosk is no longer active."
                };
                return;
            }


            context.HttpContext.Items.Add("eKiosk", kiosk);

            await next();
        }
    }

    public class EKioskCodeEnableSwaggerAttribute : Attribute
    {
    }
}
