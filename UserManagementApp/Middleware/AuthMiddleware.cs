using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using UserManagementApp.Models;

namespace UserManagementApp.Middleware
{
    public class AuthMiddleware
    {
        private readonly RequestDelegate _next;

        public AuthMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, ApplicationDbContext dbContext)
        {
            var path = context.Request.Path;

            if (path.StartsWithSegments("/Account/Login") ||
                path.StartsWithSegments("/Account/Register") ||
                path.StartsWithSegments("/Account/VerifyEmail"))
            {
                await _next(context);
                return;
            }

            var userId = context.Session.GetInt32("UserId");
            if (userId == null)
            {
                context.Response.Redirect("/Account/Login");
                return;
            }

            var user = await dbContext.Users
                .FirstOrDefaultAsync(u => u.Id == userId.Value);

            if (user == null || user.Status == UserStatus.Blocked)
            {
                context.Session.Clear();
                context.Response.Redirect("/Account/Login");
                return;
            }

            await _next(context);
        }
    }
}