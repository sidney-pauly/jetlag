
using Microsoft.AspNetCore.HttpLogging;
using Smartin.Jetlag_Server.Middleware;
using Smartin.Jetlag_Server.Services.DataAccess;
using Smartin.Jetlag_Server.Services.DataAccess.MongoDB;

namespace Jetlag_Server__
{
    public class Program
    {
        public static void Main(string[] args)
        {



            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddLogging(c =>
            {
                c.AddConsole();
            });
            builder.Services.AddHttpLogging(c =>
            {
                c.LoggingFields = HttpLoggingFields.RequestPath;

            });

            builder.Services.AddSingleton<JWTService>();
            builder.Services.Configure<JWTOptions>(builder.Configuration.GetSection("Auth:Jwt"));

            AddJetlagServices(builder.Services);

            var app = builder.Build();

            app.UseHttpLogging();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // app.UseHttpsRedirection();

            app.UseAuthorization();

            app.UseCors(b => b.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin());

            app.MapControllers();

            app.Run();
        }

        public static void AddJetlagServices(IServiceCollection services)
        {
            services.AddTransient<TryAuthMiddleware>();
            // services.AddTransient<RequireAuthMiddleware>();
            services.AddSingleton<IDataAccess, MongoDataAccess>();
        }
    }
}