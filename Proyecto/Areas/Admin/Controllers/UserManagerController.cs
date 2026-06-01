using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto.Data.Repository.Interfaces;
using Proyecto.Models;
using Proyecto.Utilities;
using System.Linq;

namespace Proyecto.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = StaticValues.Role_Admin)]
    public class UserManagerController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private IWebHostEnvironment _webHostEnvironment;

        public UserManagerController(IUnitOfWork unitOfWork,
                                     UserManager<ApplicationUser> userManager,
                                     RoleManager<IdentityRole> roleManager,
                                     IWebHostEnvironment webHostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _roleManager = roleManager;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Modify(string? id)
        {
            ApplicationUser applicationUser = new ApplicationUser();

            if (id == null)
            {
                return View(applicationUser);
            }

            ApplicationUser userFromDb = _unitOfWork.ApplicationUser.Get(x => x.Id == id);

            if (userFromDb == null)
            {
                return NotFound();
            }

            var userRoles = await _userManager.GetRolesAsync(userFromDb);
            userFromDb.Role = userRoles.FirstOrDefault();

            ViewBag.Roles = _roleManager.Roles.ToList();

            return View(userFromDb);
        }

        [HttpPost]
        public async Task<IActionResult> Modify(ApplicationUser applicationUser) 
        {
            var userToUpdate = await _userManager.FindByIdAsync(applicationUser.Id);

            if (userToUpdate == null)
            {
                return Json(new { success = false, message = "Error modifying user: User not found." });
            }

            userToUpdate.Address = applicationUser.Address;
            userToUpdate.Name = applicationUser.Name;
            userToUpdate.LastName = applicationUser.LastName;
            userToUpdate.isEnable = applicationUser.isEnable;

            var currentRoles = await _userManager.GetRolesAsync(userToUpdate);
            var selectedRole = applicationUser.Role; 
            userToUpdate.Role = selectedRole;

            if (!string.IsNullOrEmpty(selectedRole) && !currentRoles.Contains(selectedRole))
            {
                var removeResult = await _userManager.RemoveFromRolesAsync(userToUpdate, currentRoles);
                if (!removeResult.Succeeded)
                {
                    ModelState.AddModelError("", "Error removing old roles.");
                    return View(applicationUser);
                }

                var addResult = await _userManager.AddToRoleAsync(userToUpdate, selectedRole);
                if (!addResult.Succeeded)
                {
                    ModelState.AddModelError("", "Error adding new role.");
                    return View(applicationUser);
                }
            }
            else if (string.IsNullOrEmpty(selectedRole) && currentRoles.Any())
            {
                var removeResult = await _userManager.RemoveFromRolesAsync(userToUpdate, currentRoles);
                if (!removeResult.Succeeded)
                {
                    ModelState.AddModelError("", "Error removing existing roles.");
                    return View(applicationUser);
                }
            }


            if (ModelState.IsValid)
            {
                var updateResult = await _userManager.UpdateAsync(userToUpdate);

                if (updateResult.Succeeded)
                {
                    TempData["success"] = "User saved successfully";
                    return RedirectToAction("Index");
                }
                else
                {
                    foreach (var error in updateResult.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }
            }

            ViewBag.Roles = _roleManager.Roles.ToList();
            return View(applicationUser);
        }

        #region API
        public IActionResult GetAll()
        {
            var applicationList = _unitOfWork.ApplicationUser.GetAll();
            return Json(new { data = applicationList });
        }

        [HttpDelete]
        public IActionResult Delete(string? id)
        {
            var userToDelete = _unitOfWork.ApplicationUser.Get(x => x.Id == id);

            if (userToDelete == null)
                return Json(new { success = false, message = "Error deleting user" });

            _unitOfWork.ApplicationUser.Remove(userToDelete);
            _unitOfWork.Save();

            return Json(new { success = true, message = "User deleted successfully" });
        }
        #endregion
    }
}