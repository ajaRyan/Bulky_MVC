using BulkyBook.DataAccess.Data;
using BulkyBook.DataAccess.Repository.IRepository;
using BulkyBook.Models;

namespace BulkyBook.DataAccess.Repository
{

    public class ApplicationUserRepository : Repository<ApplicationIdentityUser>, IApplicationUserRepository
    {
        private readonly ApplicationDbContext _Db;
        public ApplicationUserRepository(ApplicationDbContext Db) : base(Db)
        {
            _Db = Db;
        }

        public void Update(ApplicationIdentityUser obj)
        {
            _Db.ApplicationUser.Update(obj);
        }

    }
}
