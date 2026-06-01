using Microsoft.AspNetCore.Mvc;
using Proyecto.Data.Repository.Interfaces;
using Proyecto.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Proyecto.Utilities;

namespace Proyecto.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class CartController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public CartController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return Redirect("/Identity/Account/Login");
            }
            return View();
        }

        private string GetCurrentUserId()
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            return claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }

        [HttpGet]
        public IActionResult GetCartData()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Json(new { cartItems = new List<CartItem>() });
            }

            var shoppingCartItems = _unitOfWork.ShoppingCartItem
                                             .GetAll(s => s.ApplicationUserId == userId, includeProperties: "Dish")
                                             .Select(s => new CartItem 
                                             {
                                                 DishId = s.DishId,
                                                 DishName = s.Dish.Name,
                                                 DishPrice = s.Dish.Price,
                                                 Quantity = s.Quantity
                                             })
                                             .ToList();

            return Json(new { cartItems = shoppingCartItems });
        }

        [HttpPost]
        public IActionResult AddToCart([FromBody] CartItem cartItem)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Json(new { success = false, message = "You must be logged in to add items to cart.", redirectUrl = "/Identity/Account/Login" });
            }

            if (cartItem == null)
            {
                return Json(new { success = false, message = "Invalid item data." });
            }

            var dish = _unitOfWork.Dish.Get(d => d.Id == cartItem.DishId);
            if (dish == null)
            {
                return Json(new { success = false, message = "Dish not found." });
            }

            var existingCartDbItem = _unitOfWork.ShoppingCartItem.Get(
                s => s.ApplicationUserId == userId && s.DishId == cartItem.DishId);

            if (existingCartDbItem != null)
            {
                existingCartDbItem.Quantity += cartItem.Quantity;
                _unitOfWork.ShoppingCartItem.Update(existingCartDbItem);
            }
            else
            {
                _unitOfWork.ShoppingCartItem.Add(new ShoppingCartItem
                {
                    ApplicationUserId = userId,
                    DishId = cartItem.DishId,
                    Quantity = cartItem.Quantity
                });
            }

            _unitOfWork.Save();

            var currentCartCount = _unitOfWork.ShoppingCartItem.GetAll(s => s.ApplicationUserId == userId).Sum(s => s.Quantity);

            return Json(new { success = true, message = $"{dish.Name} added to cart!", cartItemCount = currentCartCount });
        }

        [HttpPost]
        public IActionResult UpdateCart([FromBody] CartItem cartItem)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Json(new { success = false, message = "You must be logged in to update your cart." });
            }

            var itemToUpdate = _unitOfWork.ShoppingCartItem.Get(
                s => s.ApplicationUserId == userId && s.DishId == cartItem.DishId);

            if (itemToUpdate != null)
            {
                if (cartItem.Quantity > 0)
                {
                    itemToUpdate.Quantity = cartItem.Quantity;
                    _unitOfWork.ShoppingCartItem.Update(itemToUpdate);
                    _unitOfWork.Save();
                    return Json(new { success = true, message = "Cart updated successfully." });
                }
                else
                {
                    _unitOfWork.ShoppingCartItem.Remove(itemToUpdate);
                    _unitOfWork.Save();
                    return Json(new { success = true, message = "Item removed from cart." });
                }
            }
            return Json(new { success = false, message = "Item not found in cart." });
        }

        [HttpPost]
        public IActionResult RemoveFromCart([FromBody] int dishId)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Json(new { success = false, message = "You must be logged in to modify your cart." });
            }

            var itemToRemove = _unitOfWork.ShoppingCartItem.Get(
                s => s.ApplicationUserId == userId && s.DishId == dishId);

            if (itemToRemove != null)
            {
                _unitOfWork.ShoppingCartItem.Remove(itemToRemove);
                _unitOfWork.Save();
                return Json(new { success = true, message = "Item removed from cart." });
            }
            return Json(new { success = false, message = "Item not found in cart." });
        }

        [HttpPost]
        public IActionResult ClearCart()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Json(new { success = false, message = "You must be logged in to clear your cart." });
            }

            var cartItemsToDelete = _unitOfWork.ShoppingCartItem.GetAll(s => s.ApplicationUserId == userId).ToList();
            _unitOfWork.ShoppingCartItem.RemoveRange(cartItemsToDelete);
            _unitOfWork.Save();

            return Json(new { success = true, message = "Cart cleared successfully." });
        }

        [HttpPost]
        public IActionResult PlaceOrder([FromBody] List<CartItem> cartItems)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Json(new { success = false, message = "You must be logged in to place an order.", redirectUrl = "/Identity/Account/Login" });
            }

            var userCartItems = _unitOfWork.ShoppingCartItem
                                         .GetAll(s => s.ApplicationUserId == userId, includeProperties: "Dish")
                                         .ToList();

            if (!userCartItems.Any())
            {
                return Json(new { success = false, message = "No items in your cart to place an order." });
            }

            ApplicationUser client = _unitOfWork.ApplicationUser.Get(u => u.Id == userId, includeProperties: "Orders");

            if (client == null) 
            {
                return Json(new { success = false, message = "Unauthorized user to place orders." });
            }

            Order order = new Order
            {
                ApplicationUserId = client.Id,
                OrderDate = DateTime.Now,
                Status = "On Time",
                LastStatusChange = DateTime.Now
            };

            _unitOfWork.Order.Add(order);
            _unitOfWork.Save();

            foreach (var item in userCartItems) 
            {
                Dish dish = item.Dish ?? _unitOfWork.Dish.Get(d => d.Id == item.DishId);
                if (dish == null)
                {
                    continue;
                }

                OrderDetail orderDetail = new OrderDetail
                {
                    OrderId = order.Id,
                    DishId = item.DishId,
                    Quantity = item.Quantity,
                    UnitPrice = dish.Price 
                };
                order.OrderDetailList.Add(orderDetail);
                _unitOfWork.OrderDetail.Add(orderDetail);
            }

            _unitOfWork.ShoppingCartItem.RemoveRange(userCartItems);

            _unitOfWork.Save();

            return Json(new { success = true, message = "Your order has been placed successfully!" });
        }
    }

    public class CartItem
    {
        public int DishId { get; set; }
        public string DishName { get; set; }
        public int DishPrice { get; set; } 
        public int Quantity { get; set; }
    }
}