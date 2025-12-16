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
    /// <summary>
    /// Membuat class repository Product yang menginherite Repository dengan Type Product dan IProductRepository
    /// Implementasi method Update dari IProductRepository
    /// </summary>
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        private readonly ApplicationDbContext _Db;
        public ProductRepository(ApplicationDbContext Db) : base(Db)
        {
            _Db = Db;
        }
        public void Update(Product obj)
        {
            //melakukan validasi danjika ada perubahan maka update data
            var DbObj = _Db.Product.FirstOrDefault(u => u.ID == obj.ID);
            if(DbObj != null)
            {
                DbObj.Title = obj.Title;
                DbObj.Description = obj.Description;
                DbObj.ISBN = obj.ISBN;
                DbObj.Author = obj.Author;
                DbObj.ListPrice = obj.ListPrice;
                DbObj.price = obj.price;
                DbObj.Price50 = obj.Price50;
                DbObj.Price100 = obj.Price100;
                DbObj.CategoryID = obj.CategoryID;
                DbObj.ProductImages = obj.ProductImages;
                //if (obj.ImgUrl != null)
                //{
                //    DbObj.ImgUrl = obj.ImgUrl;
                //}
                //    _Db.Product.Update(obj);
            }
          
        }
    }
}
