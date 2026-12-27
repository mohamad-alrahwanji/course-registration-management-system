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
    public class StudentsController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            PagedRequest request = new()
            {
                ColumnToSort = "Id"
            };
            PagedResult<Student> result = StudentService.GetPaged(request);

            StudentListViewModel model = new StudentListViewModel
            {
                Request = request,
                Result = result
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult Search(PagedRequest request)
        {
            PagedResult<Student> result = StudentService.GetPaged(request);

            StudentListViewModel model = new StudentListViewModel
            {
                Result = result,
                Request = request
            };

            return PartialView("_StudentTable", model);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View(new StudentViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(StudentViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Password))
            {
                ModelState.AddModelError(nameof(model.Password), "Password cannot be empty.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            UserWithPassword userWithPassword = new UserWithPassword
            {
                Username = model.Username,
                FullName = model.FullName,
                Password = model.Password!,
                IsActive = model.IsActive
            };

            Student student = new Student
            {
                StudentNumber = model.StudentNumber,
                Email = model.Email,
                Phone = model.Phone
            };

            try
            {
                TransactionResult result = StudentService.Add(userWithPassword, student);

                if (result.IsSucceeded)
                {
                    return RedirectToAction("Index");
                }

                if (result.Errors != null && result.Errors.Count > 0)
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Message ?? "The student could not be added.");
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "The student could not be added.");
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
            var student = StudentService.GetById(id);

            if (student == null)
            {
                return NotFound();
            }

            var model = new StudentViewModel
            {
                Id = student.Id,
                Username = student.Username,
                FullName = student.FullName,
                StudentNumber = student.StudentNumber,
                Email = student.Email,
                Phone = student.Phone,
                IsActive = student.IsActive
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(StudentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var existingStudent = StudentService.GetById(model.Id);

            if (existingStudent == null)
            {
                return NotFound();
            }

            var user = new UserWithPassword
            {
                Id = existingStudent.UserId,
                Username = model.Username,
                FullName = model.FullName,
                Password = model.Password ?? string.Empty,
                IsActive = model.IsActive
            };

            var student = new Student
            {
                Id = existingStudent.Id,
                UserId = existingStudent.UserId,
                StudentNumber = model.StudentNumber,
                Email = model.Email,
                Phone = model.Phone
            };

            try
            {
                TransactionResult result = StudentService.Edit(student, user);

                if (result.IsSucceeded)
                {
                    return RedirectToAction("Index");
                }

                if (result.Errors != null && result.Errors.Count > 0)
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Message ?? "The student could not be edited.");
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "The student could not be edited.");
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
                Student? student = StudentService.GetById(id);

                if (student == null)
                {
                    return NotFound();
                }

                TransactionResult result = StudentService.Delete(student);

                if (!result.IsSucceeded)
                {
                    TempData["Error"] = result.Errors?.FirstOrDefault()?.Message ?? "Student could not be deleted.";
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