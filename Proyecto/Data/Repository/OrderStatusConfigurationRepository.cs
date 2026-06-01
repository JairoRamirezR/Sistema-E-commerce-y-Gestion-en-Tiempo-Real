using Proyecto.Data.Repository.Interfaces;
using Proyecto.Models;

namespace Proyecto.Data.Repository
{
    public class OrderStatusConfigurationRepository : Repository<OrderStatusConfiguration>, IOrderStatusConfigurationRepository
    {
        private ApplicationDbContext _db;
        public OrderStatusConfigurationRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void Update(OrderStatusConfiguration orderStatusConfiguration)
        {
            _db.OrderStatusConfigurations.Update(orderStatusConfiguration);
        }
    }
}
