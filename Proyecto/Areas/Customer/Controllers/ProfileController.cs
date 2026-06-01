using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Proyecto.Data.Repository.Interfaces;
using Proyecto.Models;
using System.Security.Claims;

namespace Proyecto.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class ProfileController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProfileController(IUnitOfWork unitOfWork,
                                 UserManager<ApplicationUser> userManager,
                                 IWebHostEnvironment webHostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Modify(string? id)
        {

            id = _userManager.GetUserId(User);

            ApplicationUser tempUser = new ApplicationUser();

            if (id == null)
            {
                return View(tempUser);
            }

            ApplicationUser tempUserFromDb = _unitOfWork.ApplicationUser.Get(x => x.Id == id);

            if (tempUserFromDb == null)
            {
                return NotFound();
            }

            return View(tempUserFromDb);

        }


        [HttpPost]
        public IActionResult Modify(ApplicationUser applicationUser)
        {

            var userTemp = _unitOfWork.ApplicationUser.Get(x => x.Id == applicationUser.Id);

            if (userTemp == null)
            {

                return Json(new { success = false, message = "Error modifying user" });
            }

            userTemp.Address = applicationUser.Address;
            userTemp.Name = applicationUser.Name;
            userTemp.LastName = applicationUser.LastName;
            userTemp.isEnable = true;

            applicationUser = userTemp;


            if (ModelState.IsValid)
            {

                if (applicationUser.Id == null)
                    return RedirectToAction("Index", "Home", new { area = "" });
                else
                    _unitOfWork.ApplicationUser.Update(userTemp);

                _unitOfWork.Save();

                TempData["success"] = "User saved successfully";

                return RedirectToAction("Index", "Home", new { area = "" });
            }



            TempData["error"] = "Error updating user";
            return RedirectToAction("Index", "Home", new { area = "" });

        }



    }
}