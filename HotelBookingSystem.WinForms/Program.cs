namespace HotelBookingSystem.WinForms;

using System;
using System.Windows.Forms;
using Application.Interfaces;
using Infrastructure.Data;
using Infrastructure.Services;
using WinForms.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;



    public static class Program
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Configurar DI
            var services = new ServiceCollection();
            
            // DbContext
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=HotelBookingDB;Trusted_Connection=True;"));

            // Servicios Application
            services.AddTransient<IUserService, UserService>();
            services.AddTransient<IHotelService, HotelService>();
            services.AddTransient<IBookingService, BookingService>();
            services.AddTransient<IAssetService, AssetService>();
            services.AddTransient<IFoodOrderService, FoodOrderService>();
            services.AddTransient<IFloorService, FloorService>();
            services.AddTransient<IRoomAssetService, RoomAssetService>();
            services.AddTransient<IRoomService, RoomService>();
            // En Program.cs
            services.AddTransient<IRoomTypeService, RoomTypeService>();
            // services.AddTransient<IFoodOptionService, FoodOptionService>();
            

            // Forms (Singleton para navegación)
            services.AddTransient<FormLogin>();
            services.AddTransient<FormAdminDashboard>();
            services.AddTransient<FormCustomerDashboard>();

            ServiceProvider = services.BuildServiceProvider();

            // Ejecutar login
            using var scope = ServiceProvider.CreateScope();
            var loginForm = scope.ServiceProvider.GetRequiredService<FormLogin>();
            Application.Run(loginForm);
        }
    }
