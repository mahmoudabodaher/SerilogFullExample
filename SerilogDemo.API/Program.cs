using SerilogDemo.API.Extensions;
using SerilogDemo.API.Middleware;


namespace SerilogDemo.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Register services
            builder.Services.AddAppLogger(builder.Environment);
            builder.Services.AddApplicationServices();
            builder.Services.AddInfrastructureServices();
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();


            var app = builder.Build();

            // Configure middleware pipeline
            if (app.Environment.IsDevelopment())
            {

            }

            app.UseGlobalExceptionHandler();
            app.UseRequestLogging();
            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();

            //Log startup
            //var logger = app.Services.GetRequiredService<SerilogDemo.Domain.Interfaces.IAppLogger>();
            //logger.LogTracker("Application started", "Program.Main");

            //Console.WriteLine("=========================================");
            //Console.WriteLine("SERILOG DEMO API STARTED");
            //Console.WriteLine("Swagger: http://localhost:5000");
            //Console.WriteLine("=========================================");

            app.Run();
        }
    }
}
