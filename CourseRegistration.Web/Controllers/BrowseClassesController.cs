using CourseRegistration.BL.Services;
using CourseRegistration.Entities;
using CourseRegistration.Web.Models;
using Framework.Common.Exceptions;
using Framework.Common.Pagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CourseRegistration.Web.Controllers
{
    [Authorize(Roles = "Student")]
    public class BrowseClassesController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int userId))
            {
                return Forbid();
            }

            var student = StudentService.GetByUserId(userId);

            PagedRequest request = new()
            {
                ColumnToSort = "Id"
            };
            PagedResult<Class> result = ClassService.GetPagedAvailable(request, student.Id);
            var activeRegistrations = RegistrationService.GetActiveByStudentId(student.Id);

            BrowseClassesViewModel model = new BrowseClassesViewModel
            {
                ActiveRegistrations = activeRegistrations,
                Request = request,
                Result = result
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult Search(PagedRequest request)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int userId))
            {
                return Forbid();
            }

            var student = StudentService.GetByUserId(userId);
            PagedResult<Class> result = ClassService.GetPagedAvailable(request, student.Id);

            BrowseClassesViewModel model = new BrowseClassesViewModel
            {
                Request = request,
                Result = result
            };

            return PartialView("_BrowseClassesTable", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(int classId)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int userId))
            {
                return Forbid();
            }

            var student = StudentService.GetByUserId(userId);

            var registration = new Registration
            {
                ClassId = classId,
                StudentId = student.Id
            };

            try
            {
                var result = RegistrationService.Add(registration);

                if (!result.IsSucceeded)
                {
                    TempData["Error"] = result.Errors?.FirstOrDefault()?.Message ?? "The registration could not be completed.";
                }
            }
            catch (BusinessException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cancel(int registrationId)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int userId))
            {
                return Forbid();
            }

            try
            {
                var student = StudentService.GetByUserId(userId);
                var activeRegistrations = RegistrationService.GetActiveByStudentId(student.Id);

                if (!activeRegistrations.Any(registration => registration.Id == registrationId))
                {
                    return Forbid();
                }

                var result = RegistrationService.Cancel(registrationId);

                if (!result.IsSucceeded)
                {
                    TempData["Error"] = "The registration could not be cancelled.";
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
