using SHDIIT.Repository.IRepository;
using System.Threading.Tasks;

namespace Proyecto.Data.Repository.Interfaces
{
    public interface IUnitOfWork
    {
        IDishRepository Dish { get; }

        IOrderRepository Order { get; }

        IOrderDetailRepository OrderDetail { get; }

        IApplicationUserRepository ApplicationUser { get; }

        IOrderStatusConfigurationRepository OrderStatusConfiguration { get; }

        IShoppingCartItemRepository ShoppingCartItem { get; }

        void Save();

        Task SaveAsync();
    }
}
