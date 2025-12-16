
using BulkyBook.DataAccess.Data;
using BulkyBook.Models;
using BulkyBook.DataAccess.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BulkyBook.DataAccess.Repository
{
    //Class inherited Repository dengan type Category, dengan begini Class tidak perlu Melakukan Implementasi untuk method di Interface IRepository, karna sudah dilakukan Class Repository
    //Class Mengimplementasikan Method dari Interface ICategoryRepository
    public class ProductImageRepository : Repository<ProductImage>, IProductImageRepository
    {
        private readonly ApplicationDbContext _Db;
        //Wajib menggirimkan database information ke base class yakni Repository karna Class tersebut memiliki Contructor Dengan parameter  Db Contex
        public ProductImageRepository(ApplicationDbContext Db) : base(Db)
        {
            _Db = Db;   
        }
        

        public void Update(ProductImage obj)
        {
            _Db.ProductImages.Update(obj);
        }
    }
}
