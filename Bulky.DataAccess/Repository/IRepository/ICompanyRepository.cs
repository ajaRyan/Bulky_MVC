using BulkyBook.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BulkyBook.DataAccess.Repository.IRepository
{
    /// <summary>
    /// Membuat Interface untuk repository Company yang menginherite IRepository dengan Type Company
    /// </summary>
    public interface ICompanyRepository : IRepository<Company>
    {
        // Method untuk mengupdate data Company
        //Dibuat terpisah karena pada IRepository hanya ada method umum seperti Add, Remove, GetAll, dll.
        void Update(Company obj);
    }
}
