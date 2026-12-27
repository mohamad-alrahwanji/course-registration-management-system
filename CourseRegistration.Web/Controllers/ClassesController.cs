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
    public class ClassesController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            PagedRequest request = new()
            {
                ColumnToSort = "Id"
            };
            PagedResult<Class> result = ClassService.GetPaged(request);

            ClassListViewModel model = new ClassListViewModel
            {
                Request = request,
                Result = result
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult Search(PagedRequest request)
        {
            PagedResult<Class> result = ClassService.GetPaged(request);

            ClassListViewModel model = new ClassListViewModel
            {
                Request = request,
                Result = result
            };

            return PartialView("_ClassTable", model);
        }

        [HttpGet]
        public IActionResult Add()
        {
            ClassViewModel model = new ClassViewModel
            {
                Courses = CourseService.GetAll()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(ClassViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Courses = CourseService.GetAll();
                return View(model);
            }

            Class courseClass = new Class
            {
                CourseId = model.CourseId,
                ClassName = model.ClassName,
                Instructor = model.Instructor,
                Capacity = model.Capacity,
                StartDate = model.StartDate.Date,
                EndDate = model.EndDate.Date,
                Schedule = model.BuildSchedule(),
                IsActive = model.IsActive
            };

            try
            {
                TransactionResult result = ClassService.Add(courseClass);

                if (result.IsSucceeded)
                {
                    return RedirectToAction("Index");
                }

                if (result.Errors != null && result.Errors.Count > 0)
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Message ?? "The class could not be added.");
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "The class could not be added.");
                }
            }
            catch (BusinessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }

            model.Courses = CourseService.GetAll();

            return View(model);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Class? courseClass = ClassService.GetById(id);

            if (courseClass == null)
            {
                return NotFound();
            }

            ClassViewModel model = new ClassViewModel
            {
                Id = courseClass.Id,
                CourseId = courseClass.CourseId,
                ClassName = courseClass.ClassName,
                Instructor = courseClass.Instructor,
                Capacity = courseClass.Capacity,
                StartDate = courseClass.StartDate,
                EndDate = courseClass.EndDate,
                IsActive = courseClass.IsActive,
                Courses = CourseService.GetAll()
            };

            if (!model.LoadSchedule(courseClass.Schedule))
            {
                TempData["Error"] = "The existing class schedule could not be loaded.";

                return RedirectToAction("Index");
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ClassViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Courses = CourseService.GetAll();
                return View(model);
            }

            Class courseClass = new Class
            {
                Id = model.Id,
                CourseId = model.CourseId,
                ClassName = model.ClassName,
                Instructor = model.Instructor,
                Capacity = model.Capacity,
                StartDate = model.StartDate.Date,
                EndDate = model.EndDate.Date,
                Schedule = model.BuildSchedule(),
                IsActive = model.IsActive
            };

            try
            {
                TransactionResult result = ClassService.Edit(courseClass);

                if (result.IsSucceeded)
                {
                    return RedirectToAction("Index");
                }

                if (result.Errors != null && result.Errors.Count > 0)
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Message ?? "The class could not be edited.");
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "The class could not be edited.");
                }
            }
            catch (BusinessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }

            model.Courses = CourseService.GetAll();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            try
            {
                Class? courseClass = ClassService.GetById(id);

                if (courseClass == null)
                {
                    return NotFound();
                }

                TransactionResult result = ClassService.Delete(courseClass);

                if (!result.IsSucceeded)
                {
                    TempData["Error"] = result.Errors?.FirstOrDefault()?.Message ?? "Class could not be deleted.";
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