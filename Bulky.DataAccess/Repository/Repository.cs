using BulkyBook.DataAccess.Data;
using BulkyBook.DataAccess.Repository.IRepository;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

//Implementasikan Interface IRepository
namespace BulkyBook.DataAccess.Repository
{
    /// <summary>
    /// Membuat class Repository yang mengimplementasi Interface IRepository
    /// Jadi class ini akan menjadi class dasar untuk repository lain yang lebih spesifik
    /// Class Lain tidak perlu mengimplementasi method CRUD lagi karena sudah ada di class ini
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class Repository<T> : IRepository<T> where T : class
    {
       
        private readonly ApplicationDbContext _Db;
        //Membuat Dbset yang akan di inisialisasi di constructor
        internal DbSet<T> DbSet;

        public Repository(ApplicationDbContext Db)
        {
            _Db = Db;
            _Db.Product.Include(u => u.Category).Include(u => u.CategoryID);
            //Set value Db Set nya menjadi class generic database = database.Set<T>
            //dengan begini akan membantu query linq jadi class akan di dapat kan dulu baru bisa implementasi kan ke method interface
            //jika tidak dilakukan maka class akan menjadi generic bukan set(_Db.T = error system cant know the class type)
            this.DbSet = _Db.Set<T>();
        }
        //Hasil dari Dbset mempersingkat query di method, yang Db.class menjadi = Db.set saja(lihat baris28)

        public void add(T entity)
        {
            
            DbSet.Add(entity);
        }


        public T Get(Expression<Func<T, bool>> filter, string? IncludeProperti = null)
        {
            //membuat variable Interface queryable untuk melakukan query ke dbset
            IQueryable<T> query = DbSet;
            query = query.Where(filter);
            if (!string.IsNullOrEmpty(IncludeProperti))
            {
                foreach (var prop in IncludeProperti.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(prop);
                }
            }
            return query.FirstOrDefault();
            //kode yang di jalan kan di atas mirip dengan filter = _Db.classname.where(filter).firstOrDefault();
        }

       
        public IEnumerable<T> GetAll(string? IncludeProperti = null)
        {
            //membuat variable Interface queryable untuk melakukan query ke dbset
            IQueryable<T> query = DbSet;
            if(!string.IsNullOrEmpty(IncludeProperti))
            {
                foreach(var prop in IncludeProperti.Split(new char[] {','}, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(prop);
                }
            }
            return query.ToList();
            //mirip seperti _Db.classname.Tolist();
        }

        public void remove(T entity)
        {
            //basic remove
            DbSet.Remove(entity);
        }

        public void removeRange(IEnumerable<T> entity)
        {
            //basic removerange
            DbSet.RemoveRange(entity);
        }
    }
}
