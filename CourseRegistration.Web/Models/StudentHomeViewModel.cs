using CourseRegistration.Entities;

namespace CourseRegistration.Web.Models
{
    public class StudentHomeViewModel
    {
        public string FullName { get; set; } = string.Empty;

        public List<Registration> RegisteredClasses { get; set; } = new();
    }
}
