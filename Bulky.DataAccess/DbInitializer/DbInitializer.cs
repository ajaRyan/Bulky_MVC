using BulkyBook.DataAccess.Data;
using BulkyBook.Models;
using BulkyBook.Utility;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BulkyBook.DataAccess.DbInitializer
{
    public class DbInitializer : IDbInitializer
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public DbInitializer(ApplicationDbContext db, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _db = db;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public void Initialize()
        {
            //If there are pending migrations, apply them
            try
            {
                if (_db.Database.GetPendingMigrations().Count() > 0)
                {
                    _db.Database.Migrate();
                }


            }
            catch (Exception ex)
            {

            }

            //Create Roles if they are not created
            if (!_roleManager.RoleExistsAsync(SD.Role_Admin).GetAwaiter().GetResult())
            {
                _roleManager.CreateAsync(new IdentityRole(SD.Roole_Cust)).GetAwaiter().GetResult();
                _roleManager.CreateAsync(new IdentityRole(SD.Role_Employee)).GetAwaiter().GetResult();
                _roleManager.CreateAsync(new IdentityRole(SD.Role_Admin)).GetAwaiter().GetResult();
                _roleManager.CreateAsync(new IdentityRole(SD.Role_Comp)).GetAwaiter().GetResult();
                //If roles are not created, then we will create admin user as well
                // Buat object user
                var adminUser = new ApplicationIdentityUser
                {
                    FullName = "Admin User",
                    UserName = "Admin123@gmail.com", // PENTING
                    Email = "Admin123@gmail.com",
                    Provinsi = "BATAM",
                    Kota = "BATAM",
                    Alamat = "BATAM",
                    PhoneNumber = "12234",
                    Kodepos = "1234556"
                };

                // Create user
                var result = _userManager.CreateAsync(adminUser, "Admin123*")
                    .GetAwaiter().GetResult();

                // Pastikan user berhasil dibuat
                if (result.Succeeded)
                {
                    _userManager.AddToRoleAsync(adminUser, SD.Role_Admin)
                        .GetAwaiter().GetResult();
                }
            }
        }
    }
}
