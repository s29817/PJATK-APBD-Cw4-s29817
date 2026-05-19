using Microsoft.EntityFrameworkCore;
using PJATK_APBD_Cw4_s29817.Models;

namespace PJATK_APBD_Cw4_s29817.Infrastructure;

public class DatabaseContext(DbContextOptions opt) : DbContext(opt)
{
    public DbSet<PCs> PCs { get; set; }
    public DbSet<PCComponents> PCComponents { get; set; }
    public DbSet<Components> Components { get; set; }
    public DbSet<ComponentTypes> ComponentTypes { get; set; }
    public DbSet<ComponentManufacturers> ComponentManufacturers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ComponentManufacturers>().HasData(
            new
            {
                Id = 1,
                Abbreviation = "INT",
                FullName = "Intel Corporation",
                FoundationDate = new DateOnly(1968, 7, 18)
            },
            new
            {
                Id = 2,
                Abbreviation = "AMD",
                FullName = "Advanced Micro Devices, Inc.",
                FoundationDate = new DateOnly(1969, 5, 1)
            },
            new
            {
                Id = 3,
                Abbreviation = "SAM",
                FullName = "Samsung Electronics Co., Ltd.",
                FoundationDate = new DateOnly(1969, 1, 13)
            }
        );

        modelBuilder.Entity<ComponentTypes>().HasData(
            new
            {
                Id = 1,
                Abbreviation = "CPU",
                Name = "Processor"
            },
            new
            {
                Id = 2,
                Abbreviation = "RAM",
                Name = "Memory"
            },
            new
            {
                Id = 3,
                Abbreviation = "SSD",
                Name = "Solid State Drive"
            }
        );

        modelBuilder.Entity<Components>().HasData(
            new
            {
                Code = "CPU-I7-147",
                Name = "Intel Core i7-14700K",
                Description = "High performance desktop processor for gaming and professional workstations.",
                ComponentManufacturerId = 1,
                ComponentTypesId = 1
            },
            new
            {
                Code = "CPU-R7-780",
                Name = "AMD Ryzen 7 7800X3D",
                Description = "Gaming processor with 3D V-Cache technology.",
                ComponentManufacturerId = 2,
                ComponentTypesId = 1
            },
            new
            {
                Code = "SSD-990PRO",
                Name = "Samsung 990 PRO 2TB",
                Description = "Fast NVMe SSD drive with PCIe 4.0 interface.",
                ComponentManufacturerId = 3,
                ComponentTypesId = 3
            }
        );

        modelBuilder.Entity<PCs>().HasData(
            new
            {
                Id = 1,
                Name = "Gaming Beast X",
                Weight = 12.5f,
                Warranty = 36,
                CreatedAt = new DateTime(2026, 5, 8, 9, 0, 0),
                Stock = 5
            },
            new
            {
                Id = 2,
                Name = "Office Mini Pro",
                Weight = 4.2f,
                Warranty = 24,
                CreatedAt = new DateTime(2026, 4, 15, 13, 30, 0),
                Stock = 12
            },
            new
            {
                Id = 3,
                Name = "Creator Workstation",
                Weight = 10.8f,
                Warranty = 48,
                CreatedAt = new DateTime(2026, 3, 20, 10, 15, 0),
                Stock = 3
            }
        );

        modelBuilder.Entity<PCComponents>().HasData(
            new
            {
                PCId = 1,
                ComponentCode = "CPU-R7-780",
                Amount = 1
            },
            new
            {
                PCId = 2,
                ComponentCode = "SSD-990PRO",
                Amount = 1
            },
            new
            {
                PCId = 3,
                ComponentCode = "CPU-I7-147",
                Amount = 1
            }
        );
    }
}