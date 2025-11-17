using System;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using HotelBookingSystem.Infrastructure.Data;

namespace HotelBookingSystem.WinForms
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            // 1. Configurar DI Container
            var services = new ServiceCollection();
        
            // 2. Registrar DbContext con connection string
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=HotelBookingDB;Trusted_Connection=True;"));
        
            // 3. Registrar Forms (por ahora vacío, lo llenaremos después)
            services.AddTransient<Form1>();
        
            // 4. Build container
            var serviceProvider = services.BuildServiceProvider();
        
            // 5. Pedir form principal
            var mainForm = serviceProvider.GetRequiredService<Form1>();
        
            // 6. Arrancar aplicación
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(mainForm);
        }
    }
}