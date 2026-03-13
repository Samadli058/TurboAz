using Microsoft.EntityFrameworkCore;
using TurboAz.Entities;

namespace TurboAz.DataAccess
{
    public class AppDbContext : DbContext
    {
        public DbSet<Car> Cars { get; set; } = null!;
        public DbSet<Brand> Brands { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Color> Colors { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=localhost;Database=TurboAzDB;User Id=sa;Password=YourStrongPass123!;TrustServerCertificate=True;Encrypt=False;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Car>()
                .Property(c => c.Qiymet)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Car>()
                .HasOne(c => c.Brand)
                .WithMany(b => b.Cars)
                .HasForeignKey(c => c.BrandId);

            modelBuilder.Entity<Car>()
                .HasOne(c => c.Color)
                .WithMany(col => col.Cars)
                .HasForeignKey(c => c.ColorId);

            modelBuilder.Entity<Car>()
                .HasOne(c => c.User)
                .WithMany(u => u.Cars)
                .HasForeignKey(c => c.UserId);

            modelBuilder.Entity<Color>().HasData(
                new Color { Id = 1, Name = "Qara" },
                new Color { Id = 2, Name = "Ag" }
            );
        }
    }
}