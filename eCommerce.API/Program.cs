using eCommerce.API.Middlewares;
using eCommerce.Core;
using eCommerce.Infrastructure;

namespace eCommerce.API;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddInfrastructure();
        builder.Services.AddCore();
        
        // Adding service controller 
        builder.Services.AddControllers();
        var app = builder.Build();

        app.UseExceptionHandling();

        // Routing
        app.UseRouting();
        
        //Auth
        app.UseAuthentication();
        app.UseAuthorization();
        
        // Controller Routes
        app.MapControllers();
        

        app.MapGet("/", () => "Hello World!");

        app.Run();
    }
}