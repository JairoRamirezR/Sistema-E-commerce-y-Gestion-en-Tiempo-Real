using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Proyecto.Data;
using Proyecto.Data.Repository.Interfaces;
using Proyecto.Models;
using Proyecto.Models.ViewModels;
using Proyecto.Utilities;
using System.Linq;

namespace Proyecto.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = StaticValues.Role_Admin)]
    public class OrderManagerController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderManagerController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            OrderFilterVM orderFilterVM = new OrderFilterVM()
            {
                StatusList = new List<SelectListItem>
                {
                    new SelectListItem { Text = "On Time", Value = "On Time" },
                    new SelectListItem { Text = "Over Time", Value = "Over Time" },
                    new SelectListItem { Text = "Delayed", Value = "Delayed" },
                    new SelectListItem { Text = "Canceled", Value = "Canceled" },
                    new SelectListItem { Text = "Delivered", Value = "Delivered" }
                }
            };

            return View(orderFilterVM);
        }

        public IActionResult OrderDetails(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            Order order = _unitOfWork.Order.Get(o => o.Id == id, includeProperties: "ApplicationUser,OrderDetailList.Dish");

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }


        #region API
        [HttpGet]
        public IActionResult GetAll(string clientNameFilter, DateTime? startDate, DateTime? endDate, string status,
                                        int draw, int start, int length)
        {
            IQueryable<Order> query = _unitOfWork.Order.GetAll(includeProperties: "ApplicationUser").AsQueryable();

            int recordsTotal = query.Count();

            if (!string.IsNullOrEmpty(clientNameFilter))
            {
                string searchLower = clientNameFilter.ToLower();
                query = query.Where(o => (o.ApplicationUser.Name.ToLower().Contains(searchLower) ||
                                            o.ApplicationUser.LastName.ToLower().Contains(searchLower) ||
                                            (o.ApplicationUser.Name + " " + o.ApplicationUser.LastName).ToLower().Contains(searchLower)));
            }

            if (startDate.HasValue)
            {
                query = query.Where(o => o.OrderDate.Date >= startDate.Value.Date);
            }

            if (endDate.HasValue)
            {
                query = query.Where(o => o.OrderDate.Date <= endDate.Value.Date);
            }

            if (!string.IsNullOrEmpty(status) && status != "All")
            {
                query = query.Where(o => o.Status == status);
            }

            int recordsFiltered = query.Count();

            query = query.OrderByDescending(o => o.Id);

            var pagedOrders = query.Skip(start).Take(length);

            var ordersData = pagedOrders.Select(o => new
            {
                orderId = o.Id,
                clientFullName = o.ApplicationUser.Name + " " + o.ApplicationUser.LastName,
                orderDate = o.OrderDate.ToString("yyyy-MM-dd HH:mm"), 
                status = o.Status
            }).ToList();

            return Json(new
            {
                draw = draw,
                recordsTotal = recordsTotal,
                recordsFiltered = recordsFiltered,
                data = ordersData
            });
        }

        [HttpGet]
        public IActionResult GetOrderDetails(int orderId)
        {
            var orderDetails = _unitOfWork.OrderDetail.GetAll(od => od.OrderId == orderId, includeProperties: "Dish")
                                                    .Select(od => new
                                                    {
                                                        dishName = od.Dish.Name,
                                                        quantity = od.Quantity,
                                                        unitPrice = od.UnitPrice
                                                    })
                                                    .ToList();

            return Json(new { data = orderDetails });
        }


        [HttpPost]
        public IActionResult ChangeOrderStatus(int orderId, string newStatus)
        {
            if (orderId == 0 || string.IsNullOrEmpty(newStatus))
            {
                return Json(new { success = false, message = "Invalid request." });
            }

            var orderFromDb = _unitOfWork.Order.Get(o => o.Id == orderId);

            if (orderFromDb == null)
            {
                return Json(new { success = false, message = "Order not found." });
            }

            orderFromDb.Status = newStatus;

            string referenceStatus = string.Empty;

            if (newStatus == "Over Time")
            {
                referenceStatus = "On Time";
            }
            else if (newStatus == "Delayed")
            {
                referenceStatus = "Over Time";
            }

            if (!string.IsNullOrEmpty(referenceStatus))
            {
                var statusConfig = _unitOfWork.OrderStatusConfiguration.Get(osc => osc.StatusName == referenceStatus);
                if (statusConfig != null)
                {
                    orderFromDb.LastStatusChange = DateTime.Now.Subtract(TimeSpan.FromMinutes(statusConfig.TimeInMinutes));
                }
                else
                {
                    orderFromDb.LastStatusChange = DateTime.Now;
                }
            }
            else
            {
                orderFromDb.LastStatusChange = DateTime.Now;
            }

            _unitOfWork.Order.Update(orderFromDb);
            _unitOfWork.Save();

            return Json(new { success = true, message = "Order status updated successfully." });
        }
        #endregion
    }
}