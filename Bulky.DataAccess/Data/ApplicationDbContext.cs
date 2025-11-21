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
        public DbSet<ApplicationIdentityUser>ApplicationUser { get; set; }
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
                new Product { ID = 1, Author = "Abdul Jahal", Description = "Horror", ISBN = "qwertyu", ListPrice = 100, price = 20, Price100= 10, Price50 = 15, Title = "Pirrate of Carrabian", CategoryID = 1, ImgUrl ="" },
                new Product { ID = 2, Author = "Abdul Jahal", Description = "Horror", ISBN = "qwertyuiop", ListPrice = 100, price = 20, Price100 = 10, Price50 = 15, Title = "Pirrate of Carrabian", CategoryID = 2, ImgUrl = "" },
                new Product { ID = 3, Author = "Abdul Jahal", Description = "Horror", ISBN = "qwert", ListPrice = 100, price = 20, Price100 = 10, Price50 = 15, Title = "Pirrate of Carrabian",CategoryID = 3, ImgUrl = ""}
                );
        }
    }
}
