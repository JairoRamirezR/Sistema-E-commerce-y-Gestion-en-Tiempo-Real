

using Proyecto.Data;
using Proyecto.Data.Repository;
using Proyecto.Models;
using SHDIIT.Repository.IRepository;

namespace SHDIIT.Repository
{
    public class ApplicationUserRepository : Repository<ApplicationUser>, IApplicationUserRepository
    {

        private ApplicationDbContext _db;

        public ApplicationUserRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void Update(ApplicationUser obj)
        {
            _db.Users.Update(obj);
        }


    }
}
