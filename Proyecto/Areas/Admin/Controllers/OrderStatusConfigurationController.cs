using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proyecto.Data.Repository.Interfaces;
using Proyecto.Models;
using Proyecto.Utilities;
using System.Collections.Generic;
using System.Linq;

namespace Proyecto.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = StaticValues.Role_Admin)]
    public class OrderStatusConfigurationController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderStatusConfigurationController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var statusConfigList = _unitOfWork.OrderStatusConfiguration
                                             .GetAll(x => x.StatusName == "On Time" ||
                                                          x.StatusName == "Over Time" ||
                                                          x.StatusName == "Delayed")
                                             .OrderBy(x => x.Id)
                                             .ToList();

            return View(statusConfigList);
        }

        [HttpPost]
        public IActionResult UpdateMultiple(List<OrderStatusConfiguration> statusConfigurations)
        {
            if (statusConfigurations == null || !statusConfigurations.Any())
            {
                TempData["error"] = "No configurations were received to update.";
                return View("Index", new List<OrderStatusConfiguration>());
            }

            if (!ModelState.IsValid)
            {
                return View("Index", statusConfigurations);
            }

            foreach (var updatedStatus in statusConfigurations)
            {
                var existingStatus = _unitOfWork.OrderStatusConfiguration.Get(x => x.Id == updatedStatus.Id);

                if (existingStatus != null)
                {
                    existingStatus.TimeInMinutes = updatedStatus.TimeInMinutes;
                    _unitOfWork.OrderStatusConfiguration.Update(existingStatus);
                }
            }

            _unitOfWork.Save();

            TempData["success"] = "Times saved successfully";
            return RedirectToAction("Index", "Home", new { area = "Customer" });
        }

        #region API
        [HttpGet]
        public IActionResult GetAllEditableStatuses()
        {
            var statusConfigList = _unitOfWork.OrderStatusConfiguration
                                             .GetAll(x => x.StatusName == "On Time" ||
                                                          x.StatusName == "Over Time" ||
                                                          x.StatusName == "Delayed")
                                             .OrderBy(x => x.Id)
                                             .ToList();
            return Json(new { data = statusConfigList });
        }
        #endregion
    }
}