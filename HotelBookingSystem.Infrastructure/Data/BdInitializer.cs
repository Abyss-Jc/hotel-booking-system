// HotelBookingSystem.Infrastructure/Data/DbInitializer.cs
using System;
using System.Linq;
using System.Threading.Tasks;
using HotelBookingSystem.Domain.Entities;
using HotelBookingSystem.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingSystem.Infrastructure.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(AppDbContext context, bool isDevelopment = true)
        {
            //Apply migrations if any
            await context.Database.MigrateAsync();

            // Seed Roles (only if they don't exist)
            if (!await context.Roles.AnyAsync())
            {
                await context.Roles.AddRangeAsync(
                    new Role { RoleName = "Admin" },
                    new Role { RoleName = "Customer" }
                );
                await context.SaveChangesAsync();
                Console.WriteLine("Roles seeded");
            }

            // Seed Assets (solo si no existen)
            if (!await context.Assets.AnyAsync())
            {
                await context.Assets.AddRangeAsync(
                    new Asset { AssetName = "Bed", Description = "Standard bed for guests" },
                    new Asset { AssetName = "TV", Description = "Television with cable channels" },
                    new Asset { AssetName = "AC", Description = "Air conditioning unit" },
                    new Asset { AssetName = "Shower", Description = "Bathroom shower" },
                    new Asset { AssetName = "Fan", Description = "Ceiling fan" }
                );
                await context.SaveChangesAsync();
                Console.WriteLine("Assets seeded");
            }

            // Seed Food Options (only if they don't exist)
            if (!await context.FoodOptions.AnyAsync())
            {
                await context.FoodOptions.AddRangeAsync(
                    new FoodOption { OptionName = "Unlimited", MealLimit = null, Price = 25.00m },
                    new FoodOption { OptionName = "Limited5", MealLimit = 5, Price = 15.00m },
                    new FoodOption { OptionName = "Limited10", MealLimit = 10, Price = 20.00m },
                    new FoodOption { OptionName = "None", MealLimit = 0, Price = 0.00m }
                );
                await context.SaveChangesAsync();
                Console.WriteLine("Food options seeded");
            }
            
            // Seed Room Types
            var standardType = await context.RoomTypes.FirstOrDefaultAsync(rt => rt.TypeName == "Standard");
            if (standardType == null)
            {
                standardType = new RoomType
                {
                    TypeName = "Standard",
                    Description = "Standard room with basic amenities",
                    BasePrice = 100.00m,
                    MaxOccupancy = 2,
                    IsActive = true,
                    CreatedAt = DateTimeOffset.UtcNow,
                    CreatedBy = 1
                };
                context.RoomTypes.Add(standardType);
                
                var deluxeType = new RoomType
                {
                    TypeName = "Deluxe",
                    Description = "Deluxe room with premium amenities",
                    BasePrice = 200.00m,
                    MaxOccupancy = 4,
                    IsActive = true,
                    CreatedAt = DateTimeOffset.UtcNow,
                    CreatedBy = 1
                };
                context.RoomTypes.Add(deluxeType);
                
                var suiteType = new RoomType
                {
                    TypeName = "Suite",
                    Description = "Luxury suite with separate living area",
                    BasePrice = 350.00m,
                    MaxOccupancy = 6,
                    IsActive = true,
                    CreatedAt = DateTimeOffset.UtcNow,
                    CreatedBy = 1
                };
                context.RoomTypes.Add(suiteType);
                
                var familyType = new RoomType
                {
                    TypeName = "Family",
                    Description = "Spacious room suitable for families",
                    BasePrice = 250.00m,
                    MaxOccupancy = 5,
                    IsActive = true,
                    CreatedAt = DateTimeOffset.UtcNow,
                    CreatedBy = 1
                };
                context.RoomTypes.Add(familyType);
                
                var cheaperType = new RoomType
                {
                    TypeName = "Economy",
                    Description = "Budget-friendly room with essential amenities",
                    BasePrice = 75.00m,
                    MaxOccupancy = 2,
                    IsActive = true,
                    CreatedAt = DateTimeOffset.UtcNow,
                    CreatedBy = 1
                };
                context.RoomTypes.Add(cheaperType);
                
                await context.SaveChangesAsync();
            }
            
            // Seed Admin User (only if not exists)
            var adminRole = await context.Roles.FirstAsync(r => r.RoleName == "Admin");
                
            // verify if admin user already exists
            if (!await context.Users.AnyAsync(u => u.Username == "admin"))
            {
                var adminUser = new User
                {
                    Username = "admin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                    FirstName = "System",
                    LastName = "Administrator",
                    Email = "admin@hotel.com",
                    Phone = "555-0001",
                    CreatedAt = DateTimeOffset.UtcNow,
                    CreatedBy = null
                };
                    
                context.Users.Add(adminUser);
                await context.SaveChangesAsync();

                context.UserRoles.Add(new UserRole 
                { 
                    UserId = adminUser.UserId, 
                    RoleId = adminRole.RoleId 
                });
                await context.SaveChangesAsync();
                Console.WriteLine("Admin user created (admin / Admin123!)");
            }
            
            

            // Seed Demo Hotel  (only in development and if no hotels exist)
            if (isDevelopment && !await context.Hotels.AnyAsync())
            {
                await SeedDemoDataAsync(context);
            }
        }

        private static async Task SeedDemoDataAsync(AppDbContext context)
        {
            var hotel = new Hotel
            {
                Name = "Grand Hotel Demo",
                Address = "123 Main St, Demo City",
                ContactPhone = "555-0100",
                Email = "info@grandhotel.demo",
                DefaultBookingHours = 24,
                IsActive = true,
                CreatedAt = DateTimeOffset.UtcNow,
                CreatedBy = 1 // Primer usuario (admin)
            };
            context.Hotels.Add(hotel);
            await context.SaveChangesAsync();
            Console.WriteLine("Demo hotel created");

            var floor = new Floor
                {
                    HotelId = hotel.HotelId,
                    FloorNumber = 1,
                    Description = "First Floor",
                    CreatedAt = DateTimeOffset.UtcNow,
                    CreatedBy = 1
                };
                context.Floors.Add(floor);
                await context.SaveChangesAsync();

                // Seed Room Types
                var standardType = await context.RoomTypes.FirstOrDefaultAsync(rt => rt.TypeName == "Standard");
                if (standardType == null)
                {
                    standardType = new RoomType
                    {
                        TypeName = "Standard",
                        Description = "Standard room with basic amenities",
                        BasePrice = 100.00m,
                        MaxOccupancy = 2,
                        IsActive = true,
                        CreatedAt = DateTimeOffset.UtcNow,
                        CreatedBy = 1
                    };
                    context.RoomTypes.Add(standardType);
                    await context.SaveChangesAsync();
                }

                // Seed Rooms with Assets
                var room101 = new Room
                {
                    FloorId = floor.FloorId,
                    RoomTypeId = standardType.RoomTypeId,
                    RoomNumber = "101",
                    IsAvailable = true,
                    IsActive = true,
                    CreatedAt = DateTimeOffset.UtcNow,
                    CreatedBy = 1
                };
                context.Rooms.Add(room101);
                await context.SaveChangesAsync();

                // Add assets to room
                var bedAsset = await context.Assets.FirstAsync(a => a.AssetName == "Bed");
                var tvAsset = await context.Assets.FirstAsync(a => a.AssetName == "TV");
                
                context.RoomAssets.AddRange(
                    new RoomAsset 
                    { 
                        RoomId = room101.RoomId, 
                        AssetId = bedAsset.AssetId, 
                        AssetStatus = AssetStatus.Working,
                        LastMaintenanceDate = DateTimeOffset.UtcNow.AddMonths(-1)
                    },
                    new RoomAsset 
                    { 
                        RoomId = room101.RoomId, 
                        AssetId = tvAsset.AssetId, 
                        AssetStatus = AssetStatus.Working,
                        LastMaintenanceDate = DateTimeOffset.UtcNow.AddMonths(-1)
                    }
                );
                await context.SaveChangesAsync();
        }

        // Resets the entire database (use with caution)
        public static async Task ResetDatabaseAsync(AppDbContext context)
        {
            Console.Write("WARNING: This will DELETE all data. Confirm? (yes/no): ");
            var response = Console.ReadLine();
            
            if (response?.ToLower() != "yes") 
            {
                Console.WriteLine("Operation cancelled.");
                return;
            }

            await context.Database.EnsureDeletedAsync();
            await context.Database.MigrateAsync();
            await InitializeAsync(context, isDevelopment: true);
            
            Console.WriteLine("Database completely reset!");
        }
    }
}