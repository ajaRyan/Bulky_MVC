using BulkyBook.Models;

namespace BulkyBook.DataAccess.Repository.IRepository
{
    public interface IApplicationUserRepository : IRepository<ApplicationIdentityUser>
    {
        void Update(ApplicationIdentityUser obj);
    }
}
