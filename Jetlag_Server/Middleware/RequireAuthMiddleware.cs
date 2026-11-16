using Smartin.Jetlag_Server.Models;
using Smartin.Jetlag_Server.Services.DataAccess;
using System.Net;

namespace Smartin.Jetlag_Server.Middleware
{

    public static class ContextUserExtenstion
    {

        public static void SetUser(this HttpContext context, UserModel model)
        {
            context.Items.Add("JETLAG_USER", model);
        }

        public static UserModel? TryGetUser(this HttpContext context)
        {
            if (!context.Items.TryGetValue("JETLAG_USER", out object? user))
                return null;

            return user as UserModel;
        }
    }

    public class TryAuthMiddleware : IMiddleware
    {

        public void Configure()
        {

        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            var authHeader = context.Request.Headers.Authorization.FirstOrDefault();

            if (authHeader == null)
            {
                await next(context);
                return;
            }

            if (!Guid.TryParse(authHeader, out var id))
            {
                await next(context);
                return;
            }

            var da = context.RequestServices.GetRequiredService<IDataAccess>();

            var user = await da.TryGetUser(id);

            if (user == null)
            {
                await next(context);
                return;
            }

            context.SetUser(user);
            await next(context);
        }

    }

    public class RequireAuthMiddleware : IMiddleware
    {

        public void Configure()
        {

        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            var authHeader = context.Request.Headers.Authorization.FirstOrDefault();

            if (authHeader == null)
            {
                await SendUnauothorized(context);
                return;
            }

            if (!Guid.TryParse(authHeader, out var id))
            {
                await SendUnauothorized(context);
                return;
            }

            var da = context.RequestServices.GetRequiredService<IDataAccess>();
            var user = await da.TryGetUser(id);

            if(user == null)
            {
                await SendUnauothorized(context);
                return;
            }

            context.SetUser(user);

            await next(context);
        }

        private async Task SendUnauothorized(HttpContext context)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            await context.Response.StartAsync();
        }
    }
}
