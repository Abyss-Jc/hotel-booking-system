
using Microsoft.EntityFrameworkCore;
using HotelBookingSystem.Domain.Entities;


namespace HotelBookingSystem.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        // DbSets for each entity
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<Hotel> Hotels { get; set; }
        public DbSet<Floor> Floors { get; set; }
        public DbSet<RoomType> RoomTypes { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Asset> Assets { get; set; }
        public DbSet<RoomAsset> RoomAssets { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<FoodOption> FoodOptions { get; set; }
        public DbSet<FoodOrder> FoodOrders { get; set; }

        //DI Constructor
         public AppDbContext(DbContextOptions<AppDbContext> options) 
             : base(options)
         {
         }

        //Connection String if DI is not used
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                
                optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=HotelBookingDB;Trusted_Connection=True;");
            }
        }

        //Model Configuration
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Mapping Enums to int
            modelBuilder.Entity<RoomAsset>()
                .Property(ra => ra.AssetStatus)
                .HasConversion<int>();

            modelBuilder.Entity<Booking>()
                .Property(b => b.BookingStatus)
                .HasConversion<int>();

            //Configuring Primary keys
            modelBuilder.Entity<User>().HasKey(u => u.UserId);
            modelBuilder.Entity<Role>().HasKey(r => r.RoleId);
            modelBuilder.Entity<UserRole>().HasKey(ur => ur.UserRoleId);
            modelBuilder.Entity<Hotel>().HasKey(h => h.HotelId);
            modelBuilder.Entity<Floor>().HasKey(f => f.FloorId);
            modelBuilder.Entity<RoomType>().HasKey(rt => rt.RoomTypeId);
            modelBuilder.Entity<Room>().HasKey(r => r.RoomId);
            modelBuilder.Entity<Asset>().HasKey(a => a.AssetId);
            modelBuilder.Entity<RoomAsset>().HasKey(ra => ra.RoomAssetId);
            modelBuilder.Entity<Booking>().HasKey(b => b.BookingId);
            modelBuilder.Entity<FoodOption>().HasKey(fo => fo.FoodOptionId);
            modelBuilder.Entity<FoodOrder>().HasKey(fo => fo.FoodOrderId);

            // Configuring relationships

            
            modelBuilder.Entity<User>()
                .HasMany(u => u.UserRoles)
                .WithOne(ur => ur.User)
                .HasForeignKey(ur => ur.UserId)
                .OnDelete(DeleteBehavior.Cascade); 

           
            modelBuilder.Entity<Role>()
                .HasMany(r => r.UserRoles)
                .WithOne(ur => ur.Role)
                .HasForeignKey(ur => ur.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            
            modelBuilder.Entity<Hotel>()
                .HasMany(h => h.Floors)
                .WithOne(f => f.Hotel)
                .HasForeignKey(f => f.HotelId)
                .OnDelete(DeleteBehavior.Cascade);

           
            modelBuilder.Entity<Floor>()
                .HasMany(f => f.Rooms)
                .WithOne(r => r.Floor)
                .HasForeignKey(r => r.FloorId)
                .OnDelete(DeleteBehavior.Cascade);

            
            modelBuilder.Entity<RoomType>()
                .HasMany(rt => rt.Rooms)
                .WithOne(r => r.RoomType)
                .HasForeignKey(r => r.RoomTypeId)
                .OnDelete(DeleteBehavior.Restrict); 

            
            modelBuilder.Entity<Room>()
                .HasMany(r => r.RoomAssets)
                .WithOne(ra => ra.Room)
                .HasForeignKey(ra => ra.RoomId)
                .OnDelete(DeleteBehavior.Cascade);

            
            modelBuilder.Entity<Asset>()
                .HasMany(a => a.RoomAssets)
                .WithOne(ra => ra.Asset)
                .HasForeignKey(ra => ra.AssetId)
                .OnDelete(DeleteBehavior.Restrict); 

            
            modelBuilder.Entity<Room>()
                .HasMany(r => r.Bookings)
                .WithOne(b => b.Room)
                .HasForeignKey(b => b.RoomId)
                .OnDelete(DeleteBehavior.Restrict); 

            
            modelBuilder.Entity<User>()
                .HasMany(u => u.Bookings)
                .WithOne(b => b.User)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict); 

            
            modelBuilder.Entity<FoodOption>()
                .HasMany(fo => fo.Bookings)
                .WithOne(b => b.FoodOption)
                .HasForeignKey(b => b.FoodOptionId)
                .OnDelete(DeleteBehavior.Restrict);
            
            modelBuilder.Entity<Booking>()
                .HasMany(b => b.FoodOrders)
                .WithOne(fo => fo.Booking)
                .HasForeignKey(fo => fo.BookingId)
                .OnDelete(DeleteBehavior.Cascade); 
            
            // Configuring Unique keys / Indexes
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Role>()
                .HasIndex(r => r.RoleName)
                .IsUnique();

            modelBuilder.Entity<Room>()
                .HasIndex(r => r.RoomNumber)
                .IsUnique();

            modelBuilder.Entity<Booking>()
                .HasIndex(b => b.BookingCode)
                .IsUnique();

            // Composite Keys
            
            modelBuilder.Entity<UserRole>()
                .HasIndex(ur => new { ur.UserId, ur.RoleId })
                .IsUnique(); 

            
            modelBuilder.Entity<FoodOption>()
                .Property(fo => fo.Price)
                .HasPrecision(18, 2); // 18 dígitos, 2 decimales

            modelBuilder.Entity<FoodOrder>()
                .Property(fo => fo.UnitPrice)
                .HasPrecision(18, 2);

            
            modelBuilder.Entity<Hotel>()
                .Property(h => h.CreatedAt)
                .HasConversion(v => v.ToUniversalTime(), v => v.ToUniversalTime());
        }
    }
}