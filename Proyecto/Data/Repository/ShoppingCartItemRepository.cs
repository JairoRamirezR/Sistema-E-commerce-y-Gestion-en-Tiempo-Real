using Proyecto.Data.Repository.Interfaces;
using Proyecto.Models;

namespace Proyecto.Data.Repository
{
    public class ShoppingCartItemRepository : Repository<ShoppingCartItem>, IShoppingCartItemRepository
    {
        private ApplicationDbContext _db;
        public ShoppingCartItemRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void Update(ShoppingCartItem shoppingCartItem)
        {
            _db.ShoppingCartItems.Update(shoppingCartItem);
        }
    }
}