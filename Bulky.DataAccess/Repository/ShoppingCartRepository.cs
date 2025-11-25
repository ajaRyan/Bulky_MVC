using BulkyBook.DataAccess.Data;
using BulkyBook.DataAccess.Repository.IRepository;
using BulkyBook.Models;

namespace BulkyBook.DataAccess.Repository
{
    public class ShoppingCartRepository : Repository<ShopingCart>, IShoppingCartRepository
    {
        private readonly ApplicationDbContext _Db;
        public ShoppingCartRepository(ApplicationDbContext Db) : base(Db)
        {
            _Db = Db;
        }

        public void Update(ShopingCart obj)
        {
            _Db.ShopingCarts.Update(obj);
        }
    }
}
