using HotelBookingSystem.WinForms.Presenters;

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

           
            var services = new ServiceCollection();
            
            
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=HotelBookingDB;Trusted_Connection=True;"));

        
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IHotelService, HotelService>();
            services.AddScoped<IBookingService, BookingService>();
            services.AddScoped<IAssetService, AssetService>();
            services.AddScoped<IFoodOrderService, FoodOrderService>();
            services.AddScoped<IFloorService, FloorService>();
            services.AddScoped<IRoomAssetService, RoomAssetService>();
            services.AddScoped<IRoomService, RoomService>();
            services.AddScoped<IRoomTypeService, RoomTypeService>();
            services.AddScoped<IFoodOptionService, FoodOptionService>();
            
            services.AddScoped<CustomerDashboardPresenter>();
            

            
            services.AddTransient<FormLogin>();
            services.AddTransient<FormAdminDashboard>();
            services.AddTransient<FormCustomerDashboard>();
            services .AddTransient<FormRegister>();

            ServiceProvider = services.BuildServiceProvider();

            
            using var scope = ServiceProvider.CreateScope();
            var loginForm = scope.ServiceProvider.GetRequiredService<FormLogin>();
            Application.Run(loginForm);
        }
    }
