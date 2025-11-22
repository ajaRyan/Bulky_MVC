using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BulkyBook.Utility
{
    /// <summary>
    /// Membuat Static Details yang dapat diakses di seluruh project
    /// Berfungsi menyimpan data konstan seperti Role user
    /// </summary>
    public static class SD
    {
        public const string Role_Admin = "Admin";
        public const string Role_Employee = "Employee";
        public const string Roole_Cust = "Customer";
        public const string Role_Comp = "Company";
        
    }
}
