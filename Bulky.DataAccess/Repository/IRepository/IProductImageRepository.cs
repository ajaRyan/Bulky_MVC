using BulkyBook.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BulkyBook.DataAccess.Repository.IRepository
{
    /// <summary>
    /// Membuat Interface untuk repository Category yang menginherite IRepository dengan Type Category
    /// </summary>
    public interface IProductImageRepository : IRepository<ProductImage>
    {
        // Method untuk mengupdate data Company
        //Dibuat terpisah karena pada IRepository hanya ada method umum seperti Add, Remove, GetAll, dll.
        void Update(ProductImage obj);

    }
}
