using Proyecto.Models;

namespace Proyecto.Data.Repository.Interfaces
{
    public interface IShoppingCartItemRepository : IRepository<ShoppingCartItem>
    {
        void Update(ShoppingCartItem shoppingCartItem);
    }
}
