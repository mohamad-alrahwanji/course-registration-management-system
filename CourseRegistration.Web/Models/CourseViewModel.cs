using System.ComponentModel.DataAnnotations;

namespace CourseRegistration.Web.Models
{
    public class CourseViewModel
    {
        public int Id {  get; set; }

        [Required(ErrorMessage = "Course code cannot be empty.")]
        [RegularExpression(@"^[A-Z]{2}[0-9]{3}$", ErrorMessage = "Course code format must be 2 uppercase letters followed by 3 digits.")]
        public string CourseCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Course name cannot be empty.")]
        [MaxLength(100, ErrorMessage = "Course name cannot exceed 100 characters.")]
        public string CourseName { get; set; } = string.Empty;

        [Range(0, 15, ErrorMessage = "Credit Hours must be between 0 and 15.")]
        public int CreditHours { get; set; }

        [MaxLength(255, ErrorMessage = "Description cannot exceed 255 characters.")]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
