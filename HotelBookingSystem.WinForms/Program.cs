using System;
using System.Windows.Forms;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using HotelBookingSystem.Infrastructure.Data;
using HotelBookingSystem.Infrastructure.Services;
using HotelBookingSystem.Application.Interfaces;

namespace HotelBookingSystem.WinForms
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
           
            var services = new ServiceCollection();

           
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=HotelBookingDB;Trusted_Connection=True;"));
            
            
            services.AddScoped<IHotelService, HotelService>();
            services.AddScoped<IBookingService, BookingService>();
            services.AddScoped<IAssetService, AssetService>();
            services.AddTransient<IRoomAssetService, RoomAssetService>();
            // services.AddTransient<IRoomService, RoomService>();
            services.AddScoped<IFloorService, FloorService>();
            services.AddScoped<IFoodOrderService, FoodOrderService>();
            
            
            services.AddTransient<MainForm>();
            
            
            
            
            
            
            var serviceProvider = services.BuildServiceProvider();
            
            
            var mainForm = serviceProvider.GetRequiredService<MainForm>();
            
            
        }
    }
}