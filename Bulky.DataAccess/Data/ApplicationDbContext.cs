using BulkyBook.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BulkyBook.DataAccess.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> option) : base(option)
        {

        }

        //Model atau refrensi untuk database menciptakan tabel dalam migrasi
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Product { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<Company> Company { get; set; }
        public DbSet<ShopingCart> ShopingCarts { get; set; }
        public DbSet<ApplicationIdentityUser> ApplicationUser { get; set; }
        public DbSet<OrderHeader> OrderHeaders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        //dummy data, membuat data baru di tabel tanpa lewat sql ssms
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Category>().HasData(
                new Category { ID = 1, Name = "Action", DisplayOrder = 1 },
                new Category { ID = 2, Name = "Adventure", DisplayOrder = 2 },
                new Category { ID = 3, Name = "History", DisplayOrder = 3 }
                );
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Product>().HasData(
                new Product { ID = 1, Author = "Abdul Jahal", Description = "Horror", ISBN = "qwertyu", ListPrice = 100, price = 20, Price100 = 10, Price50 = 15, Title = "Pirrate of Carrabian", CategoryID = 1 },
                new Product { ID = 2, Author = "Abdul Jahal", Description = "Horror", ISBN = "qwertyuiop", ListPrice = 100, price = 20, Price100 = 10, Price50 = 15, Title = "Pirrate of Carrabian", CategoryID = 2},
                new Product { ID = 3, Author = "Abdul Jahal", Description = "Horror", ISBN = "qwert", ListPrice = 100, price = 20, Price100 = 10, Price50 = 15, Title = "Pirrate of Carrabian", CategoryID = 3}
                );
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Company>().HasData(
                new Company { ID = 1, Name = "Abdul Jahal", Alamat = "Jl. Merdeka No.1", Kota = "Jakarta", Provinsi = "DKI Jakarta", KodePos = "10110", PhoneNumber = "081234567890" },
                new Company { ID = 2, Name = "Siti Aminah", Alamat = "Jl. Sudirman No.2", Kota = "Bandung", Provinsi = "Jawa Barat", KodePos = "40111", PhoneNumber = "089876543210" },
                new Company { ID = 3, Name = "Budi Santoso", Alamat = "Jl. Diponegoro No.3", Kota = "Surabaya", Provinsi = "Jawa Timur", KodePos = "60112", PhoneNumber = "087654321098" },
                new Company { ID = 4, Name = "Dewi Lestari", Alamat = "Jl. Gatot Subroto No.4", Kota = "Medan", Provinsi = "Sumatera Utara", KodePos = "20113", PhoneNumber = "086543210987" }

                );

        }
    }
}
