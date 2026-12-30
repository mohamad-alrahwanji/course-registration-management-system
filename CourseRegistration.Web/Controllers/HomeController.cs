using CourseRegistration.BL.Services;
using CourseRegistration.Entities;
using CourseRegistration.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;

namespace CourseRegistration.Web.Controllers
{
    public class HomeController : Controller
    {
        [Authorize]
        public IActionResult Index()
        {
            if (User.IsInRole("Administrator"))
            {
                return AdminDashboard();
            }
            else
            {
                return StudentDashboard();
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        private IActionResult AdminDashboard()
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

            List<Class> classes = ClassService.GetActive();

            AdminHomeViewModel model = new AdminHomeViewModel
            {
                MostPopulatedClasses = classes.OrderByDescending(c => (float)c.RegisteredCount / c.Capacity).Take(3).ToList(),
                LeastPopulatedClasses = classes.OrderBy(c => (float)c.RegisteredCount / c.Capacity).Take(3).ToList(),
                FullName = user.FullName
            };

            return View("AdminDashboard", model);
        }

        private IActionResult StudentDashboard()
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int userId))
            {
                return Forbid();
            }

            Student student = StudentService.GetByUserId(userId);

            List<Registration> classes = RegistrationService.GetActiveByStudentId(student.Id);

            StudentHomeViewModel model = new StudentHomeViewModel
            {
                RegisteredClasses = classes,
                FullName = student.FullName
            };

            return View("StudentDashboard", model);
        }
    }
}
