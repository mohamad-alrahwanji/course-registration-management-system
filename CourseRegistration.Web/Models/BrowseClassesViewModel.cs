using CourseRegistration.Entities;

namespace CourseRegistration.Web.Models
{
    public class BrowseClassesViewModel
    {
        public List<Class> AvailableClasses { get; set; } = new();
        public List<Registration> ActiveRegistrations { get; set; } = new();
    }
}
