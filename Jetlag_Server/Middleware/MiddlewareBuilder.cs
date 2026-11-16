namespace Smartin.Jetlag_Server.Middleware
{
    public class TryAuthMiddlewareBuilder
    {
        public void Configure(IApplicationBuilder app)
        {
            app.UseMiddleware<TryAuthMiddleware>();
        }
    }

    public class RequireAuthMiddlewareBuilder
    {
        public void Configure(IApplicationBuilder app)
        {
            app.UseMiddleware<RequireAuthMiddleware>();
        }
    }

}
