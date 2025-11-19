using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
//menciptakan generate method untuk Query Crud Linq
namespace BulkyBook.DataAccess.Repository.IRepository
{
    //Interface bersifat generic(T) dan T di tetapkan sebagai class
    public interface IRepository<T> where T : class
    {
        //interface method dengan return type IEnumerable = menggulang list dalam list = ibarat nya Tolist();
        IEnumerable<T> GetAll(string? IncludeProperti = null);
        //Mendapatan object yang ada dari list(table) dan di filter dengan kondisi apa menggunakan Func Generic;
        //Note gak usah dipikirkan kali syntax nya kalo kata course, yang penting ingat
        T Get(Expression<Func<T, bool>> filter, string? IncludeProperti = null);
        //Ibarat cuma db.add 
        void add(T entity);
        //ibrata db.remove
        void remove(T entity);
        //ibarat db.removerange
        void removeRange(IEnumerable<T> entity);
    }
}
