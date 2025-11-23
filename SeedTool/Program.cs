// HotelBookingSystem.SeedTool/Program.cs
using System;
using System.Threading.Tasks;
using HotelBookingSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelBookingSystem.SeedTool
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // Configura DI
            var services = new ServiceCollection();
            
            // IMPORTANTE: Usa la misma cadena de conexión que tu app principal
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    "Server=(localdb)\\MSSQLLocalDB;Database=HotelBookingDB;Trusted_Connection=True;",
                    b => b.MigrationsAssembly("HotelBookingSystem.Infrastructure")
                )
            );

            var serviceProvider = services.BuildServiceProvider();

            using (var scope = serviceProvider.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                if (args.Length == 0)
                {
                    ShowHelp();
                    return;
                }

                switch (args[0].ToLower())
                {
                    case "--seed":
                        Console.WriteLine("🌱 Seeding database...");
                        await DbInitializer.InitializeAsync(context, isDevelopment: true);
                        Console.WriteLine("✅ Seeding completed successfully!");
                        break;

                    case "--reset":
                        Console.WriteLine("🔄 Resetting database...");
                        await DbInitializer.ResetDatabaseAsync(context);
                        Console.WriteLine("✅ Reset completed!");
                        break;

                    case "--check":
                        var canConnect = await context.Database.CanConnectAsync();
                        Console.WriteLine(canConnect ? "✅ Database is accessible" : "❌ Cannot connect to database");
                        break;

                    default:
                        ShowHelp();
                        break;
                }
            }
        }

        static void ShowHelp()
        {
            Console.WriteLine(@"
HotelBookingSystem Database Tool
Usage:
  dotnet run -- --seed      # Seed initial data (if empty)
  dotnet run -- --reset     # Reset ALL data and reseed
  dotnet run -- --check     # Test database connection

Examples:
  cd HotelBookingSystem.SeedTool
  dotnet run -- --seed
            ");
        }
    }
}