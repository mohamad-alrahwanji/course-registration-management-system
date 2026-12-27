using CourseRegistration.BL.Services;
using CourseRegistration.Entities;
using CourseRegistration.Web.Models;
using Framework.Common.Exceptions;
using Framework.Common.Pagination;
using Framework.Common.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseRegistration.Web.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class CoursesController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            PagedRequest request = new()
            {
                ColumnToSort = "Id"
            };
            PagedResult<Course> result = CourseService.GetPaged(request);

            CourseListViewModel model = new CourseListViewModel
            {
                Request = request,
                Result = result
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult Search(PagedRequest request)
        {
            var result = CourseService.GetPaged(request);

            CourseListViewModel model = new CourseListViewModel
            {
                Request = request,
                Result = result
            };

            return PartialView("_CourseTable", model);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View(new CourseViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(CourseViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            Course course = new Course
            {
                CourseCode = model.CourseCode,
                CourseName = model.CourseName,
                CreditHours = model.CreditHours,
                Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description,
                IsActive = model.IsActive
            };

            try
            {
                TransactionResult result = CourseService.Add(course);

                if (result.IsSucceeded)
                {
                    return RedirectToAction("Index");
                }

                if (result.Errors != null && result.Errors.Count > 0)
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Message ?? "The course could not be added.");
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "The course could not be added.");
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
            Course? course = CourseService.GetById(id);

            if (course == null)
            {
                return NotFound();
            }

            CourseViewModel model = new CourseViewModel
            {
                Id = course.Id,
                CourseCode = course.CourseCode,
                CourseName = course.CourseName,
                CreditHours = course.CreditHours,
                Description = course.Description,
                IsActive = course.IsActive
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(CourseViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            Course course = new Course
            {
                Id = model.Id,
                CourseCode = model.CourseCode,
                CourseName = model.CourseName,
                CreditHours = model.CreditHours,
                Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description,
                IsActive = model.IsActive
            };

            try
            {
                TransactionResult result = CourseService.Edit(course);

                if (result.IsSucceeded)
                {
                    return RedirectToAction("Index");
                }

                if (result.Errors != null && result.Errors.Count > 0)
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Message ?? "The course could not be edited.");
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "The course could not be edited.");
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
            try
            {
                Course? course = CourseService.GetById(id);

                if (course == null)
                {
                    return NotFound();
                }

                TransactionResult result = CourseService.Delete(course);

                if (!result.IsSucceeded)
                {
                    TempData["Error"] = result.Errors?.FirstOrDefault()?.Message ?? "Course could not be deleted.";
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
