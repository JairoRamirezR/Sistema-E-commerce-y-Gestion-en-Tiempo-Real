using Proyecto.Models;

namespace Proyecto.Data.Repository.Interfaces
{
    public interface IOrderRepository : IRepository<Order>
    {
        void Update(Order order);
    }
}
