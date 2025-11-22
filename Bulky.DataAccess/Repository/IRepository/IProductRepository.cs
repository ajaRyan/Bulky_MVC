using BulkyBook.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BulkyBook.DataAccess.Repository.IRepository
{
    /// <summary>
    /// Interfacea untuk repository Product yang menginherite IRepository dengan Type Product
    /// </summary>
    public interface IProductRepository : IRepository<Product>
    {
        void Update(Product obj);
    }
}
