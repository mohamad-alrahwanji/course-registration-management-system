using CourseRegistration.BL.Services;
using CourseRegistration.Entities;
using CourseRegistration.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseRegistration.Web.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class RegistrationReportsController : Controller
    {
        public IActionResult Index(int? selectedCourseId, string? selectedClassName, string columnToSort = "Id", bool sortDescending = false)
        {
            var model = BuildReportModel(selectedCourseId, selectedClassName, columnToSort, sortDescending);

            return View(model);
        }

        public IActionResult Filter(int? selectedCourseId, string? selectedClassName, string columnToSort = "Id", bool sortDescending = false)
        {
            var model = BuildReportModel(selectedCourseId, selectedClassName, columnToSort, sortDescending);

            return PartialView("_RegistrationReport", model);
        }

        public IActionResult Details(int classId)
        {
            List<RegistrationReport> registrations = RegistrationService.GetByClassId(classId);

            return PartialView("_ClassRegistrations", registrations);
        }

        private RegistrationReportViewModel BuildReportModel(int? selectedCourseId, string? selectedClassName, string columnToSort = "Id", bool sortDescending = false)
        {
            RegistrationReportViewModel model = new RegistrationReportViewModel
            {
                Courses = CourseService.GetAll(),
                Classes = selectedCourseId.HasValue ? ClassService.GetByCourseId(selectedCourseId.Value) : ClassService.GetAll(),
                SelectedCourseId = selectedCourseId,
                ColumnToSort = columnToSort,
                SortDescending = sortDescending
            };

            if (selectedCourseId.HasValue)
            {
                model.ClassNames = model.Classes.Select(c => c.ClassName).Distinct().ToList();

                if (!string.IsNullOrWhiteSpace(selectedClassName))
                {
                    model.Classes = model.Classes.Where(c => c.ClassName == selectedClassName).ToList();
                    model.SelectedClassName = selectedClassName;
                }
            }

            string[] allowedColumns = { "Id", "CourseCode", "CourseName", "ClassName", "Instructor", "Capacity", "RegisteredCount", "StartDate", "EndDate", "Schedule" };

            if (!allowedColumns.Contains(model.ColumnToSort))
            {
                model.ColumnToSort = "Id";
            }

            var property = typeof(Class).GetProperty(model.ColumnToSort) ?? typeof(Class).GetProperty("Id")!;

            model.Classes = model.SortDescending
                ? model.Classes.OrderByDescending(c => property.GetValue(c)).ToList()
                : model.Classes.OrderBy(c => property.GetValue(c)).ToList();

            return model;
        }
    }
}