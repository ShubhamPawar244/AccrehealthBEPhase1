using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

//

using Microsoft.Extensions.DependencyInjection;
using WebAPI.Services.AuditModule;

//
namespace WebAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var host = CreateHostBuilder(args).Build();
           // InitializeSeedData(host);
            host.Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });


        // ✅ ADD THIS METHOD
        // private static async Task InitializeSeedData(IHost host)
        // {
        //     using var scope = host.Services.CreateScope();
        //     var services = scope.ServiceProvider;
        //     var env = services.GetRequiredService<IWebHostEnvironment>();
        //     var logger = services.GetRequiredService<ILogger<Program>>();
        //     try
        //     {

        //         if (env.IsDevelopment())
        //         {
        //             var seedService = services.GetRequiredService<IAMSeedDataService>();
        //             await seedService.InitializeAsync();
        //         }
        //         else
        //         {
        //             logger.LogInformation("Not in development environment. Skipping seed data.");
        //         }
        //     }
        //     catch (Exception ex)
        //     {

        //         logger.LogError(ex, "An error occurred while seeding the database.");

        //         // Only throw in development to see the error
        //         if (env.IsDevelopment())
        //             throw;
        //     }
        // }
        

    }
}
