using BulkyBook.Models;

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
