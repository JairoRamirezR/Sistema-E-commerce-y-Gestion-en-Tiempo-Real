using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Proyecto.Data;
using Proyecto.Data.Repository.Interfaces;
using Proyecto.Models;
using Proyecto.Utilities;

namespace Proyecto.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = StaticValues.Role_Admin)]
    public class DishController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private IWebHostEnvironment _webHostEnvironment;

        public DishController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Upsert(int? id)
        {
            Dish dish = new Dish();

            if (id == null || id == 0)
            {
                return View(dish);
            }

            Dish dishFromDb = _unitOfWork.Dish.Get(x => x.Id == id);

            if (dishFromDb == null)
            {
                return NotFound();
            }

            return View(dishFromDb);
        }

        [HttpPost]
        public IActionResult Upsert(Dish dish, IFormFile? file)
        {
            if (ModelState.IsValid)
            {
                if (file != null)
                {
                    string wwwRootPath = _webHostEnvironment.WebRootPath;
                    string fileName = Guid.NewGuid().ToString();
                    string extension = Path.GetExtension(file.FileName);
                    var uploads = Path.Combine(wwwRootPath, @"images/dishes");

                    if (dish.ImageURL != null)
                    {
                        var oldImageURL = Path.Combine(wwwRootPath, dish.ImageURL);

                        if (oldImageURL != Path.Combine(uploads, Utilities.StaticValues.Image_DefaultName))
                            if (System.IO.File.Exists(oldImageURL))
                                System.IO.File.Delete(oldImageURL);
                    }

                    using (var fileStream = new FileStream(Path.Combine(uploads, fileName + extension), FileMode.Create))
                    {
                        file.CopyTo(fileStream);
                    }

                    dish.ImageURL = @"\images\dishes\" + fileName + extension;
                }
                else
                {
                    if (dish.Id == 0)
                    {
                        dish.ImageURL = @"\images\dishes\" + Utilities.StaticValues.Image_DefaultName;
                    }
                }

                if (dish.Id == 0)
                    _unitOfWork.Dish.Add(dish);
                else
                    _unitOfWork.Dish.Update(dish);

                _unitOfWork.Save();

                TempData["success"] = "Dish saved successfully";
            }

            return RedirectToAction("Index");
        }

        #region API
        public IActionResult GetAll()
        {
            var dishList = _unitOfWork.Dish.GetAll();
            return Json(new { data = dishList });
        }

        [HttpDelete]
        public IActionResult Delete(int? id)
        {
            var dishToDelete = _unitOfWork.Dish.Get(x => x.Id == id);

            if (dishToDelete == null)
                return Json(new { success = false, message = "Error deleting dish" });

            _unitOfWork.Dish.Remove(dishToDelete);
            _unitOfWork.Save();

            return Json(new { success = true, message = "Dish deleted successfully" });
        }
        #endregion
    }
}
