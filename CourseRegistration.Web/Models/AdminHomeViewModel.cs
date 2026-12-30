using CourseRegistration.Entities;

namespace CourseRegistration.Web.Models
{
    public class AdminHomeViewModel
    {
        public string FullName { get; set; } = string.Empty;
        public List<Class> MostPopulatedClasses { get; set; } = new();
        public List<Class> LeastPopulatedClasses { get; set; } = new();
    }
}
