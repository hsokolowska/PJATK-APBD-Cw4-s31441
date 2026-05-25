using ComputerManager.Models;
using Microsoft.EntityFrameworkCore;

namespace ComputerManager.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<PC> PCs { get; set; }
        public DbSet<Component> Components { get; set; }
        public DbSet<PCComponent> PCComponents { get; set; }
        public DbSet<ComponentType> ComponentTypes { get; set; }
        public DbSet<ComponentManufacturers> ComponentManufacturers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // PC
            modelBuilder.Entity<PC>(e =>
            {
                e.HasKey(p => p.Id);
                e.Property(p => p.Name).IsRequired().HasMaxLength(50);
                e.Property(p => p.Weight).IsRequired();
                e.Property(p => p.Warranty).IsRequired();
                e.Property(p => p.CreatedAt).IsRequired();
                e.Property(p => p.Stock).IsRequired();
            });

            // Component
            modelBuilder.Entity<Component>(e =>
            {
                e.HasKey(c => c.Code);
                e.Property(c => c.Code).HasMaxLength(10);
                e.Property(c => c.Name).IsRequired().HasMaxLength(300);
            });

            // PCComponent - klucz złożony
            modelBuilder.Entity<PCComponent>(e =>
            {
                e.HasKey(pc => new { pc.PCId, pc.ComponentCode });

                e.HasOne(pc => pc.PC)
                 .WithMany(p => p.PCComponents)
                 .HasForeignKey(pc => pc.PCId);

                e.HasOne(pc => pc.Component)
                 .WithMany(c => c.PCComponents)
                 .HasForeignKey(pc => pc.ComponentCode);
            });

            // ComponentType
            modelBuilder.Entity<ComponentType>(e =>
            {
                e.HasKey(ct => ct.Id);
                e.Property(ct => ct.Abbreviation).IsRequired().HasMaxLength(30);
                e.Property(ct => ct.Name).IsRequired().HasMaxLength(150);
            });

            // ComponentManufacturer
            modelBuilder.Entity<ComponentManufacturers>(e =>
            {
                e.HasKey(cm => cm.Id);
                e.Property(cm => cm.Abbreviation).IsRequired().HasMaxLength(30);
                e.Property(cm => cm.FullName).IsRequired().HasMaxLength(300);
                e.Property(cm => cm.FoundationDate).IsRequired();
            });

            // Seed data
            modelBuilder.Entity<ComponentType>().HasData(
                new ComponentType { Id = 1, Abbreviation = "CPU", Name = "Procesor" },
                new ComponentType { Id = 2, Abbreviation = "GPU", Name = "Karta graficzna" },
                new ComponentType { Id = 3, Abbreviation = "RAM", Name = "Pamięć operacyjna" }
            );

            modelBuilder.Entity<ComponentManufacturers>().HasData(
                new ComponentManufacturers { Id = 1, Abbreviation = "Intel", FullName = "Intel Corporation", FoundationDate = new DateOnly(1968, 7, 18) },
                new ComponentManufacturers { Id = 2, Abbreviation = "AMD", FullName = "Advanced Micro Devices", FoundationDate = new DateOnly(1969, 5, 1) },
                new ComponentManufacturers { Id = 3, Abbreviation = "NVIDIA", FullName = "NVIDIA Corporation", FoundationDate = new DateOnly(1993, 4, 5) }
            );

            modelBuilder.Entity<Component>().HasData(
                new Component { Code = "CPU-I9", Name = "Intel Core i9", ComponentManufacturerId = 1, ComponentTypeId = 1 },
                new Component { Code = "GPU-RTX4", Name = "NVIDIA RTX 4090", ComponentManufacturerId = 3, ComponentTypeId = 2 },
                new Component { Code = "RAM-32GB", Name = "DDR5 32GB", ComponentManufacturerId = 2, ComponentTypeId = 3 }
            );

            modelBuilder.Entity<PC>().HasData(
                new PC { Id = 1, Name = "Gaming Beast X", Weight = 12.5f, Warranty = 36, CreatedAt = new DateTime(2026, 5, 8, 9, 0, 0), Stock = 5 },
                new PC { Id = 2, Name = "Office Mini Pro", Weight = 4.2f, Warranty = 24, CreatedAt = new DateTime(2026, 4, 15, 13, 30, 0), Stock = 12 },
                new PC { Id = 3, Name = "Workstation Pro", Weight = 8.0f, Warranty = 48, CreatedAt = new DateTime(2026, 3, 1, 10, 0, 0), Stock = 3 }
            );

            modelBuilder.Entity<PCComponent>().HasData(
                new PCComponent { PCId = 1, ComponentCode = "CPU-I9", Amount = 1 },
                new PCComponent { PCId = 1, ComponentCode = "GPU-RTX4", Amount = 2 },
                new PCComponent { PCId = 2, ComponentCode = "RAM-32GB", Amount = 4 }
            );
        }
    }
}
