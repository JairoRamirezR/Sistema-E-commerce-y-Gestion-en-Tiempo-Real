using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proyecto.Data.Repository.Interfaces;
using Proyecto.Models;
using Proyecto.Utilities;
using System.Linq;

namespace Proyecto.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = StaticValues.Role_Admin + "," + StaticValues.Role_Chef)]
    public class OrderController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        private static Order _lastDeliveredOrder = null;
        private static string _lastDeliveredOrderStatusBeforeDelivery = null;
        private static DateTime? _lastDeliveredOrderLastStatusChangeBeforeDelivery = null;

        public async Task<IActionResult> Index()
        {
            var allOrders = (await _unitOfWork.Order.GetAllAsync(
                filter: o => o.Status != "Canceled" && o.Status != "Delivered",
                includeProperties: "OrderDetailList.Dish,ApplicationUser"
            )).OrderBy(o => o.OrderDate)
              .ToList();

            var orderStatusConfigs = (await _unitOfWork.OrderStatusConfiguration.GetAllAsync()).ToList();

            bool changesMade = false;

            foreach (var order in allOrders)
            {
                var originalStatus = order.Status;

                var onTimeLimit = orderStatusConfigs.FirstOrDefault(osc => osc.StatusName == "On Time")?.TimeInMinutes ?? 0;
                var overTimeLimit = orderStatusConfigs.FirstOrDefault(osc => osc.StatusName == "Over Time")?.TimeInMinutes ?? 0;
                var delayedLimit = orderStatusConfigs.FirstOrDefault(osc => osc.StatusName == "Delayed")?.TimeInMinutes ?? 0;

                TimeSpan timeElapsed = DateTime.Now - order.LastStatusChange;
                double minutesElapsed = timeElapsed.TotalMinutes;

                if (minutesElapsed <= onTimeLimit)
                {
                    order.Status = "On Time";
                }
                else if (minutesElapsed <= overTimeLimit)
                {
                    order.Status = "Over Time";
                }
                else
                {
                    order.Status = "Delayed";
                }

                if (order.Status != originalStatus)
                {
                    _unitOfWork.Order.Update(order);
                    changesMade = true;
                }
            }

            if (changesMade)
            {
                await _unitOfWork.SaveAsync();
            }

            var ordersToDisplay = allOrders.Take(10).ToList();

            ViewBag.HasMoreOrders = allOrders.Count > 10;

            return View(ordersToDisplay);
        }

        [HttpPost]
        public async Task<IActionResult> MarkDelivered(int id, List<int> visibleOrderIds)
        {
            var orderToMarkDelivered = await _unitOfWork.Order.GetAsync(o => o.Id == id);
            if (orderToMarkDelivered == null)
            {
                return Json(new { success = false, message = "Order not found." });
            }

            _lastDeliveredOrderStatusBeforeDelivery = orderToMarkDelivered.Status;
            _lastDeliveredOrderLastStatusChangeBeforeDelivery = orderToMarkDelivered.LastStatusChange;
            _lastDeliveredOrder = orderToMarkDelivered;

            orderToMarkDelivered.Status = "Delivered";
            orderToMarkDelivered.LastStatusChange = DateTime.Now;

            _unitOfWork.Order.Update(orderToMarkDelivered);
            await _unitOfWork.SaveAsync();

            var allActiveOrders = (await _unitOfWork.Order.GetAllAsync(
                filter: o => o.Status != "Canceled" && o.Status != "Delivered",
                orderBy: q => q.OrderBy(o => o.OrderDate),
                includeProperties: "OrderDetailList.Dish,ApplicationUser"
            )).ToList();

            var orderStatusConfigs = (await _unitOfWork.OrderStatusConfiguration.GetAllAsync()).ToList();
            foreach (var order in allActiveOrders)
            {
                var onTimeLimit = orderStatusConfigs.FirstOrDefault(osc => osc.StatusName == "On Time")?.TimeInMinutes ?? 0;
                var overTimeLimit = orderStatusConfigs.FirstOrDefault(osc => osc.StatusName == "Over Time")?.TimeInMinutes ?? 0;
                var delayedLimit = orderStatusConfigs.FirstOrDefault(osc => osc.StatusName == "Delayed")?.TimeInMinutes ?? 0;

                TimeSpan timeElapsed = DateTime.Now - order.LastStatusChange;
                double minutesElapsed = timeElapsed.TotalMinutes;

                if (minutesElapsed <= onTimeLimit)
                {
                    order.Status = "On Time";
                }
                else if (minutesElapsed <= overTimeLimit)
                {
                    order.Status = "Over Time";
                }
                else
                {
                    order.Status = "Delayed";
                }
            }

            var nextOrderInQueue = allActiveOrders
                                        .FirstOrDefault(o => !visibleOrderIds.Contains(o.Id) && o.Id != id);

            var updatedActiveOrdersCount = allActiveOrders.Count(o => o.Id != id);

            bool hasMoreQueue = updatedActiveOrdersCount > 10;

            if (nextOrderInQueue != null)
            {
                var nextOrderForUI = new
                {
                    id = nextOrderInQueue.Id,
                    clientName = nextOrderInQueue.ApplicationUser?.Name,
                    clientLastName = nextOrderInQueue.ApplicationUser?.LastName,
                    orderDate = nextOrderInQueue.OrderDate.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ"),
                    status = nextOrderInQueue.Status,
                    orderDetailList = nextOrderInQueue.OrderDetailList?.Select(od => new { quantity = od.Quantity, dishName = od.Dish.Name }).ToList()
                };
                return Json(new { success = true, message = "Order marked as delivered.", nextOrder = nextOrderForUI, hasMoreQueue = hasMoreQueue });
            }
            else
            {
                return Json(new { success = true, message = "Order marked as delivered. No more orders in queue.", hasMoreQueue = hasMoreQueue });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UndoLastDelivery(int id)
        {
            if (_lastDeliveredOrder == null || _lastDeliveredOrder.Id != id)
            {
                return Json(new { success = false, message = "The order to undo does not match the last delivered order, or no delivery was recorded for undo." });
            }

            var orderToRestore = await _unitOfWork.Order.GetAsync(o => o.Id == id, includeProperties: "OrderDetailList.Dish,ApplicationUser");

            if (orderToRestore == null)
            {
                return Json(new { success = false, message = "Order not found for undo." });
            }

            if (orderToRestore.Status != "Delivered")
            {
                return Json(new { success = false, message = "Order is not marked as delivered." });
            }

            orderToRestore.Status = _lastDeliveredOrderStatusBeforeDelivery;
            orderToRestore.LastStatusChange = _lastDeliveredOrderLastStatusChangeBeforeDelivery.Value;
            _unitOfWork.Order.Update(orderToRestore);
            await _unitOfWork.SaveAsync();

            _lastDeliveredOrder = null;
            _lastDeliveredOrderStatusBeforeDelivery = null;
            _lastDeliveredOrderLastStatusChangeBeforeDelivery = null;

            var restoredOrderForUI = new
            {
                id = orderToRestore.Id,
                clientName = orderToRestore.ApplicationUser?.Name,
                clientLastName = orderToRestore.ApplicationUser?.LastName,
                orderDate = orderToRestore.OrderDate.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ"),
                status = orderToRestore.Status,
                orderDetailList = orderToRestore.OrderDetailList?.Select(od => new { quantity = od.Quantity, dishName = od.Dish.Name }).ToList()
            };

            return Json(new { success = true, message = "Last delivery undone.", order = restoredOrderForUI });
        }

        [HttpGet]
        public async Task<IActionResult> GetActiveOrders()
        {
            var allOrders = (await _unitOfWork.Order.GetAllAsync(
                filter: o => o.Status != "Canceled" && o.Status != "Delivered",
                orderBy: q => q.OrderBy(o => o.OrderDate),
                includeProperties: "OrderDetailList.Dish,ApplicationUser"
            )).ToList();

            var orderStatusConfigs = (await _unitOfWork.OrderStatusConfiguration.GetAllAsync()).ToList();

            bool changesMade = false;

            foreach (var order in allOrders)
            {
                var originalStatus = order.Status;

                var onTimeLimit = orderStatusConfigs.FirstOrDefault(osc => osc.StatusName == "On Time")?.TimeInMinutes ?? 0;
                var overTimeLimit = orderStatusConfigs.FirstOrDefault(osc => osc.StatusName == "Over Time")?.TimeInMinutes ?? 0;
                var delayedLimit = orderStatusConfigs.FirstOrDefault(osc => osc.StatusName == "Delayed")?.TimeInMinutes ?? 0;

                TimeSpan timeElapsed = DateTime.Now - order.LastStatusChange;
                double minutesElapsed = timeElapsed.TotalMinutes;

                if (minutesElapsed <= onTimeLimit)
                {
                    order.Status = "On Time";
                }
                else if (minutesElapsed <= overTimeLimit)
                {
                    order.Status = "Over Time";
                }
                else
                {
                    order.Status = "Delayed";
                }

                if (order.Status != originalStatus)
                {
                    _unitOfWork.Order.Update(order);
                    changesMade = true;
                }
            }

            if (changesMade)
            {
                await _unitOfWork.SaveAsync();
            }

            var ordersToDisplay = allOrders.Take(10).ToList();
            bool hasMoreQueue = allOrders.Count > 10;

            var ordersForUI = ordersToDisplay.Select(o => new
            {
                id = o.Id,
                clientName = o.ApplicationUser?.Name,
                clientLastName = o.ApplicationUser?.LastName,
                orderDate = o.OrderDate.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ"),
                status = o.Status,
                orderDetailList = o.OrderDetailList?.Select(od => new { quantity = od.Quantity, dishName = od.Dish.Name }).ToList()
            }).ToList();

            return Json(new { success = true, orders = ordersForUI, hasMoreQueue = hasMoreQueue });
        }
    }
}