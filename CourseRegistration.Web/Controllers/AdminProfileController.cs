using CourseRegistration.BL.Services;
using CourseRegistration.Entities;
using CourseRegistration.Web.Models;
using Framework.Common.Exceptions;
using Framework.Common.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CourseRegistration.Web.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class AdminProfileController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int userId))
            {
                return Forbid();
            }

            User? user = UserService.GetById(userId);

            if (user == null)
            {
                return NotFound();
            }

            AdminProfileViewModel model = new AdminProfileViewModel
            {
                Username = user.Username,
                FullName = user.FullName
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(AdminProfileViewModel model)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int userId))
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            User? user = UserService.GetById(userId);

            if (user == null)
            {
                return NotFound();
            }

            UserWithPassword updatedUser = new UserWithPassword
            {
                Id = user.Id,
                Username = model.Username,
                FullName = model.FullName,
                Role = user.Role,
                IsActive = user.IsActive,
                Password = model.Password ?? string.Empty
            };

            try
            {
                TransactionResult result = UserService.Edit(updatedUser);

                if (result.IsSucceeded)
                {
                    TempData["Success"] = "Your profile has been updated successfully.";
                    return RedirectToAction("Index");
                }

                if (result.Errors != null && result.Errors.Count > 0)
                {
                    foreach (var error in result.Errors)
                    {
                        if (error.Status == "0100")
                        {
                            ModelState.AddModelError(nameof(model.Username), error.Message ?? "Username already exists.");
                        }
                        else
                        {
                            ModelState.AddModelError(string.Empty, error.Message ?? "Your details could not be updated.");
                        }
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Your details could not be updated.");
                }
            }
            catch (BusinessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }

            return View("Index", model);
        }
    }
}