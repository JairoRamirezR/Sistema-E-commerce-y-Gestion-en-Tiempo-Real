using Proyecto.Models;

namespace Proyecto.Data.Repository.Interfaces
{
    public interface IOrderStatusConfigurationRepository : IRepository<OrderStatusConfiguration>
    {
        void Update(OrderStatusConfiguration orderStatusConfiguration);
    }
}
