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
    [Authorize(Roles = "Student")]
    public class StudentProfileController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            if(!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int userId))
            {
                return Forbid();
            }

            Student student = StudentService.GetByUserId(userId);

            StudentProfileViewModel model = new StudentProfileViewModel
            {
                Username = student.Username,
                StudentNumber = student.StudentNumber,
                FullName = student.FullName,
                Phone = student.Phone,
                Email = student.Email,
            };

            return View(model);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult Edit(StudentProfileViewModel model)
        {
            if(!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int userId))
            {
                return Forbid();
            }

            Student student = StudentService.GetByUserId(userId);

            model.Email = student.Email;
            model.StudentNumber = student.StudentNumber;

            ModelState.Remove(nameof(model.Email));
            ModelState.Remove(nameof(model.StudentNumber));

            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            Student updatedStudent = new Student
            {
                Id = student.Id,
                UserId = userId,
                FullName = model.FullName,
                Username = model.Username,
                Phone = model.Phone,
                Email = model.Email,
                StudentNumber = model.StudentNumber,
                IsActive = student.IsActive
            };

            try
            {
                TransactionResult result = StudentService.UpdateStudentProfile(updatedStudent, model.Password);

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
