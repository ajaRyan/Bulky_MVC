using BulkyBook.Models;

namespace BulkyBook.DataAccess.Repository.IRepository
{
    public interface IShoppingCartRepository : IRepository<ShopingCart>
    {
        void Update(ShopingCart obj);
    }
}
