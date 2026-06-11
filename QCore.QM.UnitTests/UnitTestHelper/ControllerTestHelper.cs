using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace QCore.QM.UnitTests.UnitTestHelper
{
    public static class ControllerTestHelper
    {
        public static T WithAuthenticatedUser<T>(this T controller, int userId = 1)
            where T : ControllerBase
        {
            var claims = new List<Claim> { new(ClaimTypes.NameIdentifier, userId.ToString()) };
            var identity = new ClaimsIdentity(claims, "TestAuth");
            var principal = new ClaimsPrincipal(identity);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = principal }
            };

            return controller;
        }
    }
}
