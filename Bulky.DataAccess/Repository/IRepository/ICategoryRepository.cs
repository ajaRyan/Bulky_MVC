using BulkyBook.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BulkyBook.DataAccess.Repository.IRepository
{
    //Interface Inheriting interface IRepository dengan Type category
    public interface ICategoryRepository : IRepository<Category>
    {
        //menambakan Update dan Save ke Interface
        void Update(Category obj);
       
    }
}
