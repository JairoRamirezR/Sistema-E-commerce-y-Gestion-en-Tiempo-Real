using Proyecto.Data.Repository.Interfaces;
using SHDIIT.Repository;
using SHDIIT.Repository.IRepository;

namespace Proyecto.Data.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private ApplicationDbContext _db;

        public IDishRepository Dish { get; private set; }

        public IOrderRepository Order { get; private set; }

        public IOrderDetailRepository OrderDetail { get; private set; }
        public IApplicationUserRepository ApplicationUser { get; private set; }

        public IOrderStatusConfigurationRepository OrderStatusConfiguration { get; private set; }

        public IShoppingCartItemRepository ShoppingCartItem { get; private set; }

        public UnitOfWork(ApplicationDbContext db)
        {
            _db = db;

            
            Dish = new DishRepository(_db);
            Order = new OrderRepository(_db);
            OrderDetail = new OrderDetailRepository(_db);
            ApplicationUser = new ApplicationUserRepository(_db);
            OrderStatusConfiguration = new OrderStatusConfigurationRepository(_db);
            ShoppingCartItem = new ShoppingCartItemRepository(_db);
        }

        public void Save()
        {
            _db.SaveChanges();
        }

        
        public async Task SaveAsync()
        {
            await _db.SaveChangesAsync();
        }
    }
}
