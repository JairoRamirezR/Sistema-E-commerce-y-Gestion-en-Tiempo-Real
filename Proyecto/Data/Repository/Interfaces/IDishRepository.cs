using Proyecto.Models;

namespace Proyecto.Data.Repository.Interfaces
{
    public interface IDishRepository : IRepository<Dish>
    {
        void Update(Dish dish);
    }
}
