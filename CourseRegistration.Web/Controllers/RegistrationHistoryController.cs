using CourseRegistration.BL.Services;
using CourseRegistration.Entities;
using CourseRegistration.Web.Models;
using Framework.Common.Pagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CourseRegistration.Web.Controllers
{
    [Authorize(Roles = "Student")]
    public class RegistrationHistoryController : Controller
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
                ColumnToSort = "Id",
                SortDescending = true
            };

            PagedResult<Registration> result = RegistrationService.GetPaged(request, student.Id);

            RegistrationHistoryViewModel model = new RegistrationHistoryViewModel
            {
                Request = request,
                Result = result
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult GetTable(PagedRequest request)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int userId))
            {
                return Forbid();
            }

            var student = StudentService.GetByUserId(userId);

            PagedResult<Registration> result = RegistrationService.GetPaged(request, student.Id);

            RegistrationHistoryViewModel model = new RegistrationHistoryViewModel
            {
                Request = request,
                Result = result
            };

            return PartialView("_RegistrationsTable", model);
        }
    }
}
