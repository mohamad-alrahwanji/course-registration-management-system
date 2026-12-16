using CourseRegistration.DAL.Repositories;
using CourseRegistration.Entities;
using Framework.Common.Pagination;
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

        internal List<Course> GetAll() => _courseRepository.GetAll();

        internal bool Add(Course course) => _courseRepository.Add(course);

        internal ValidationResult Validate(Course course) => _courseRepository.Validate(course);

        internal bool Delete(Course course) => _courseRepository.Delete(course.Id);

        internal bool Edit(Course course) => _courseRepository.Edit(course);

        internal List<Course> Search(string searchText) => _courseRepository.Search(searchText);

        internal PagedResult<Course> GetPaged(PagedRequest request) => _courseRepository.GetPaged(request);

        internal Course? GetById(int id) => _courseRepository.GetById(id);
    }
}