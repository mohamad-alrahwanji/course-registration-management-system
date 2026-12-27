using CourseRegistration.BL.Services;
using CourseRegistration.Entities;
using CourseRegistration.Web.Models;
using Framework.Common.Exceptions;
using Framework.Common.Pagination;
using Framework.Common.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CourseRegistration.Web.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class UsersController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            PagedRequest request = new()
            {
                ColumnToSort = "Id"
            };
            PagedResult<User> result = UserService.GetPaged(request);

            UserListViewModel model = new UserListViewModel()
            {
                Request = request,
                Result = result
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult Search(PagedRequest request)
        {
            PagedResult<User> result = UserService.GetPaged(request);

            UserListViewModel model = new UserListViewModel()
            {
                Request = request,
                Result = result
            };

            return PartialView("_UserTable", model);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View(new UserViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(UserViewModel model)
        {
            if(string.IsNullOrWhiteSpace(model.Password))
            {
                ModelState.AddModelError(nameof(model.Password), "Password cannot be empty.");
            }

            if(!ModelState.IsValid)
            {
                return View(model);
            }

            UserWithPassword user = new UserWithPassword
            {
                Username = model.Username,
                FullName = model.FullName,
                Password = model.Password!,
                IsActive = model.IsActive,
                Role = "Administrator"
            };

            try
            {
                TransactionResult result = UserService.Add(user);

                if(result.IsSucceeded)
                {
                    return RedirectToAction("Index");
                }

                if (result.Errors != null && result.Errors.Count > 0)
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Message ?? "The user could not be added.");
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "The user could not be added.");
                }
            }
            catch (BusinessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var user = UserService.GetById(id);

            if(user == null)
            {
                return NotFound();
            }

            if(user.Role == "Student")
            {
                var student = StudentService.GetByUserId(id);
                return RedirectToAction("Edit", "Students", new { id = student.Id });
            }

            var model = new UserViewModel
            {
                Id = id,
                Username = user.Username,
                FullName = user.FullName,
                IsActive = user.IsActive
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(UserViewModel model)
        {
            if (User.FindFirstValue(ClaimTypes.NameIdentifier) == model.Id.ToString() && !model.IsActive)
            {
                ModelState.AddModelError(nameof(model.IsActive), "You cannot deactivate your own account.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var existingUser = UserService.GetById(model.Id);

            if(existingUser == null)
            {
                return NotFound();
            }

            if (existingUser.Role != "Administrator")
            {
                return Forbid();
            }

            var user = new UserWithPassword
            {
                Id = model.Id,
                Username = model.Username,
                FullName = model.FullName,
                IsActive = model.IsActive,
                Role = existingUser.Role
            };

            if(model.Password != null)
            {
                user.Password = model.Password;
            }

            try
            {
                TransactionResult result = UserService.Edit(user);

                if (result.IsSucceeded)
                {
                    return RedirectToAction("Index");
                }

                if (result.Errors != null && result.Errors.Count > 0)
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Message ?? "The user could not be edited.");
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "The user could not be edited.");
                }
            }
            catch (BusinessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            if (User.FindFirstValue(ClaimTypes.NameIdentifier) == id.ToString())
            {
                TempData["Error"] = "You cannot delete your own account.";
                return RedirectToAction("Index");
            }

            try
            {
                User? user = UserService.GetById(id);

                if (user == null)
                {
                    return NotFound();
                }

                TransactionResult result;

                if (user.Role == "Student")
                {
                    var student = StudentService.GetByUserId(id);

                    result = StudentService.Delete(student);
                }
                else
                {
                    result = UserService.Delete(user);
                }

                if (!result.IsSucceeded)
                {
                    TempData["Error"] = result.Errors?.FirstOrDefault()?.Message ?? "User could not be deleted.";
                }
            }
            catch (BusinessException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("Index");
        }
    }
}
