using CourseRegistration.Entities;

namespace CourseRegistration.Web.Models
{
    public class RegistrationReportViewModel
    {
        public List<Course> Courses { get; set; } = new();
        public List<Class> Classes { get; set; } = new();
        public List<string> ClassNames { get; set; } = new();
        public int? SelectedCourseId { get; set; }
        public string? SelectedClassName { get; set; }
        public string ColumnToSort { get; set; } = "Id";
        public bool SortDescending { get; set; } = false;
    }
}