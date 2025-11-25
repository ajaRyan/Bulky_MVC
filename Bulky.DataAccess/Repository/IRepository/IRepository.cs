using System.Linq.Expressions;
//menciptakan generate method untuk Query Crud Linq
namespace BulkyBook.DataAccess.Repository.IRepository
{
    /// <summary>
    /// Membuat Generic Interface untuk CRUD Linq
    /// interface ini akan di Inherit ke Interface lain yang lebih spesifik
    /// Bersifat Generic dengan Type T yang dibatasi class saja
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IRepository<T> where T : class
    {
        //interface method dengan return type IEnumerable = menggulang list dalam list = ibarat nya Tolist();
        /// <summary>
        /// Expresision yang digunakan disebut expression predicate
        /// Digunakan untuk membuat query dinamis dengan filter where
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="IncludeProperti"></param>
        /// <returns></returns>
        /// 
        //IncludeProperti = untuk include navigasi properti
        IEnumerable<T> GetAll(Expression<Func<T, bool>>? filter = null, string? IncludeProperti = null);
        T Get(Expression<Func<T, bool>> filter, string? IncludeProperti = null, bool isTracked = false);
        //Ibarat cuma db.Add 
        void Add(T entity);
        //ibrata db.Remove
        void Remove(T entity);
        //ibarat db.removerange
        void RemoveRange(IEnumerable<T> entity);
    }
}
