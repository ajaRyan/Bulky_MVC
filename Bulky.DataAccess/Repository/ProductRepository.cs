using BulkyBook.DataAccess.Data;
using BulkyBook.DataAccess.Repository.IRepository;
using BulkyBook.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BulkyBook.DataAccess.Repository
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        private readonly ApplicationDbContext _Db;
        public ProductRepository(ApplicationDbContext Db) : base(Db)
        {
            _Db = Db;
        }
        public void Update(Product obj)
        {
            _Db.Product.Update(obj);
        }
    }
}
