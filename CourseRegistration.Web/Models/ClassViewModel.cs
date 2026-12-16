using CourseRegistration.Entities;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace CourseRegistration.Web.Models
{
    public class ClassViewModel : IValidatableObject
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a course.")]
        public int CourseId { get; set; }

        [Required(ErrorMessage = "Class name cannot be empty.")]
        [MaxLength(50, ErrorMessage = "Class name cannot exceed 50 characters.")]
        public string ClassName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Instructor cannot be empty.")]
        [MaxLength(50, ErrorMessage = "Instructor cannot exceed 50 characters.")]
        public string Instructor { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Capacity must be greater than zero.")]
        public int Capacity { get; set; }

        public DateTime StartDate { get; set; } = DateTime.Today;
        public DateTime EndDate { get; set; } = DateTime.Today;

        public bool Sunday { get; set; }
        public bool Monday { get; set; }
        public bool Tuesday { get; set; }
        public bool Wednesday { get; set; }
        public bool Thursday { get; set; }
        public bool Friday { get; set; }
        public bool Saturday { get; set; }

        public TimeOnly StartTime { get; set; } = new TimeOnly(9, 0);
        public TimeOnly EndTime { get; set; } = new TimeOnly(10, 0);

        public bool IsActive { get; set; } = true;

        public List<Course> Courses { get; set; } = new();

        private List<string> GetSelectedDays()
        {
            List<string> days = new();

            if (Sunday) days.Add("Sun");
            if (Monday) days.Add("Mon");
            if (Tuesday) days.Add("Tue");
            if (Wednesday) days.Add("Wed");
            if (Thursday) days.Add("Thu");
            if (Friday) days.Add("Fri");
            if (Saturday) days.Add("Sat");

            return days;
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            List<ValidationResult> errors = new();

            if (GetSelectedDays().Count == 0)
            {
                errors.Add(new ValidationResult("Please select at least one day."));
            }

            if (StartTime >= EndTime)
            {
                errors.Add(new ValidationResult("Start time must be before end time."));
            }

            if (StartDate.Date >= EndDate.Date)
            {
                errors.Add(new ValidationResult("Start date must be before end date."));
            }

            return errors;
        }

        public string BuildSchedule()
        {
            string startTime = StartTime.ToString("h:mm tt", CultureInfo.InvariantCulture);
            string endTime = EndTime.ToString("h:mm tt", CultureInfo.InvariantCulture);

            return $"{string.Join("/", GetSelectedDays())} {startTime} - {endTime}";
        }

        public bool LoadSchedule(string schedule)
        {
            string[] parts = schedule.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length != 6 || parts[3] != "-")
            {
                return false;
            }

            if (!TimeOnly.TryParseExact(parts[1] + " " + parts[2], "h:mm tt",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out TimeOnly startTime))
            {
                return false;
            }

            if (!TimeOnly.TryParseExact(parts[4] + " " + parts[5], "h:mm tt",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out TimeOnly endTime))
            {
                return false;
            }

            Sunday = parts[0].Contains("Sun");
            Monday = parts[0].Contains("Mon");
            Tuesday = parts[0].Contains("Tue");
            Wednesday = parts[0].Contains("Wed");
            Thursday = parts[0].Contains("Thu");
            Friday = parts[0].Contains("Fri");
            Saturday = parts[0].Contains("Sat");

            StartTime = startTime;
            EndTime = endTime;

            return true;
        }
    }
}