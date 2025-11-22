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
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _Db;
        public ICategoryRepository Category { get; private set; }

        public IProductRepository Product { get; private set; }
        public ICompanyRepository Company { get; private set; }

        public UnitOfWork(ApplicationDbContext Db)
        {
            _Db = Db;
            Category = new CategoryRepository( _Db);
            Product = new ProductRepository(_Db);
            Company = new CompanyRepository(_Db);
        }

        public void Save()
        {
            _Db.SaveChanges();
        }
    }
}
