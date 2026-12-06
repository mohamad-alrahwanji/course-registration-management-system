using CourseRegistration.DAL.Repositories;
using CourseRegistration.Entities;
using Framework.Common.Results;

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

        internal bool Add(Course course) => _courseRepository.Add(course);

        internal ValidationResult Validate(Course course) => _courseRepository.Validate(course);

        internal bool Delete(Course course)
        {
            return _courseRepository.Delete(course.Id);
        }

        internal bool Edit(Course course) => _courseRepository.Edit(course);

        internal List<Course> Search(string searchText) => _courseRepository.Search(searchText);

    }
}