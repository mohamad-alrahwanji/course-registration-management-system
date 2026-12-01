using CourseRegistration.DAL.Repositories;
using CourseRegistration.Entities;
using System.Text.RegularExpressions;
using Framework.Common.Exceptions;

namespace CourseRegistration.BL.Managers
{
    internal class CourseManager
    {
        private readonly CourseRepository _courseRepository;

        internal CourseManager()
        {
            _courseRepository = new CourseRepository();
        }

        internal List<Course> GetAll()
        {
            return _courseRepository.GetAll();
        }

        internal bool Add(Course course)
        {
            if (course == null) throw new ArgumentNullException(nameof(course));

            bool isCourseCodeValid = Regex.IsMatch(course.CourseCode, @"^[A-Z]{2}[0-9]{3}$");

            if (!isCourseCodeValid) throw new BusinessException("Course code format must be 2 uppercase letters followed by 3 digits.");
            if (string.IsNullOrWhiteSpace(course.CourseName)) throw new BusinessException("Course name cannot be empty.");
            if (course.CreditHours < 0 || course.CreditHours > 15) throw new BusinessException("Credit Hours must be between 0 and 15.");
            if (course.CourseName.Length > 100) throw new BusinessException("Course name cannot exceed 100 characters.");
            if (course.Description?.Length > 255) throw new BusinessException("Description cannot exceed 255 characters.");
            if (_courseRepository.CourseCodeExists(course.CourseCode)) throw new BusinessException($"Course code {course.CourseCode} already exists.");
            if (_courseRepository.CourseNameExists(course.CourseName)) throw new BusinessException($"Course name {course.CourseName} already exists.");

            return _courseRepository.Add(course);
        }

        internal bool Delete(Course course)
        {
            return _courseRepository.Delete(course.Id);
        }

        internal bool Edit(Course course)
        {
            bool isCourseCodeValid = Regex.IsMatch(course.CourseCode, @"^[A-Z]{2}[0-9]{3}$");

            if (!isCourseCodeValid) throw new BusinessException("Course code format must be 2 uppercase letters followed by 3 digits.");
            if (string.IsNullOrWhiteSpace(course.CourseName)) throw new BusinessException("Course name cannot be empty.");
            if (course.CreditHours < 0 || course.CreditHours > 15) throw new BusinessException("Credit Hours must be between 0 and 15.");
            if (course.CourseName.Length > 100) throw new BusinessException("Course name cannot exceed 100 characters.");
            if (course.Description?.Length > 255) throw new BusinessException("Description cannot exceed 255 characters.");
            if (_courseRepository.CourseCodeExists(course.CourseCode, course.Id)) throw new BusinessException($"Course code {course.CourseCode} already exists.");
            if (_courseRepository.CourseNameExists(course.CourseName, course.Id)) throw new BusinessException($"Course name {course.CourseName} already exists.");

            return _courseRepository.Edit(course);
        }

        internal List<Course> Search(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText)) return GetAll();
            return _courseRepository.Search(searchText.Trim());
        }

    }
}