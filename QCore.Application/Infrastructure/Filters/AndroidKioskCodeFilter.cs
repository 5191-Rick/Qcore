using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Primitives;
using Microsoft.OpenApi.Models;
using QCore.QM.DAL.Interface;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace QCore.Infrastructure.Filters
{
    public class AndroidKioskCodeFilter : ActionFilterAttribute, IOperationFilter
    {
        public readonly string HeaderName = "Android-Kiosk-Code";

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
                .OfType<AndroidKioskCodeEnableSwaggerAttribute>()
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

            StringValues aKioskCode;
            var hasHeader = context.HttpContext.Request.Headers.TryGetValue(HeaderName, out aKioskCode);

            if (!hasHeader)
            {
                context.Result = new ContentResult
                {
                    StatusCode = 400,
                    Content = "Missing required header."
                };
                return;
            }

            var aKioskCodeStr = aKioskCode.ToString();

            var kiosk = await kioskMgr.GetKioskViaCode(aKioskCodeStr);

            if(kiosk == null) 
            {
                context.Result = new ContentResult
                {
                    StatusCode = 400,
                    Content = "Invalid Android Kiosk Code."
                };
                return;
            }

            context.HttpContext.Items.Add("AndroidKiosk", kiosk);

            await next();
        }
    }

    public class AndroidKioskCodeEnableSwaggerAttribute : Attribute
    {
    }
}
