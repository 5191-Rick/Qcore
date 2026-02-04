using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.Primitives;
using Microsoft.OpenApi.Models;
using QCore.QM.Common;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace QCore.Infrastructure.Filters
{
    public class RequireModulePermissionFilter : ActionFilterAttribute
    {
        public ModuleEnum ModulePermission { get; set; }

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            base.OnActionExecuting(context);

            var userMgr = context.HttpContext.RequestServices.GetService<IQCoreUserMgr>();
            var user = await GetContextUser(context, userMgr);

            if (user == null)
            {
                return;
            }

            if (!(await userMgr.HasModulePermissionAsync(user.Guid, ModulePermission)))
            {
                context.Result = new ContentResult
                {
                    StatusCode = 403,
                    Content = "Missing permission."
                };
                return;
            }

            await next();
        }

        private async Task<User?> GetContextUser(ActionExecutingContext context, IQCoreUserMgr userMgr)
        {
            var claims = context.HttpContext?.User?.Claims;
            if (claims == null)
            {
                context.Result = new ContentResult
                {
                    StatusCode = 401,
                    Content = "Claims is null!"
                };
                return null;
            }
            
            var idClaim = claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.NameIdentifier);
            if (idClaim == null)
            {
                context.Result = new ContentResult
                {
                    StatusCode = 401,
                    Content = "Claims do not contain User Id!"
                };
                return null;
            }
            
            int id = int.Parse(idClaim.Value);
            return await userMgr.GetAsync(id);
        }
    }
}
