
using Proyecto.Data.Repository.Interfaces;
using Proyecto.Models;

namespace SHDIIT.Repository.IRepository
{
    public interface IApplicationUserRepository : IRepository<ApplicationUser>
    {

        void Update(ApplicationUser obj);

    }
}
