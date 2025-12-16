using BulkyBook.DataAccess.Data;
using BulkyBook.DataAccess.Repository.IRepository;

namespace BulkyBook.DataAccess.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _Db;
        public ICategoryRepository Category { get; private set; }
        public IProductRepository Product { get; private set; }
        public ICompanyRepository Company { get; private set; }
        public IShoppingCartRepository ShoppingCart { get; private set; }
        public IApplicationUserRepository ApplicationUser { get; private set; }

        public IOrderDetailRepository OrderDetail { get; private set; }

        public IOrderHeaderRepository OrderHeader { get; private set; }
        public IProductImageRepository ProductImage { get; private set; }

        public UnitOfWork(ApplicationDbContext Db)
        {
            _Db = Db;
            ProductImage = new ProductImageRepository(_Db);
            Category = new CategoryRepository(_Db);
            Product = new ProductRepository(_Db);
            Company = new CompanyRepository(_Db);
            ShoppingCart = new ShoppingCartRepository(_Db);
            ApplicationUser = new ApplicationUserRepository(_Db);
            OrderDetail = new OrderDetailRepository(_Db);
            OrderHeader = new OrderHeaderRepository(_Db);

        }

        public void Save()
        {
            _Db.SaveChanges();
        }
    }
}
