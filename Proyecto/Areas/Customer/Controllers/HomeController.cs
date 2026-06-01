using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Proyecto.Data.Repository.Interfaces;
using Proyecto.Models;
using Proyecto.Utilities;

namespace Proyecto.Areas.Customer.Controllers;

[Area("Customer")]
public class HomeController : Controller
{
    private readonly IUnitOfWork _unitOfWork;

    public HomeController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public IActionResult Index()
    {
        if (!User.Identity.IsAuthenticated)
        {
            return Redirect("/Identity/Account/Login");
        }
        if (User.IsInRole(StaticValues.Role_Chef))
        {
            return Redirect("/Admin/Order");
        }

        IEnumerable<Dish> dishList = _unitOfWork.Dish.GetAll();
        return View(dishList);
    }

    public IActionResult Details(int id)
    {
        Dish dish = _unitOfWork.Dish.Get(m => m.Id == id);

        if (dish == null)
            return NotFound();

        return View(dish);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    #region API
    public IActionResult GetAll()
    {
        var dishList = _unitOfWork.Dish.GetAll(d => d.IsActive == true);
        return Json(new { data = dishList });
    }
    public IActionResult Get(int id)
    {
        var dishSelect = _unitOfWork.Dish.Get(c => c.Id == id);
        return Json(new { dish = dishSelect });
    }
    #endregion
}
