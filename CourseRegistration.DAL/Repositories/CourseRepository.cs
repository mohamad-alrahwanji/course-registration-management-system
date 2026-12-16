using CourseRegistration.DAL.DataProviders;
using CourseRegistration.Entities;
using Framework.Common.Pagination;
using Framework.Common.Results;

namespace CourseRegistration.DAL.Repositories
{
    public class CourseRepository : RepositoryBase<Course>
    {
        public List<Course> GetAll() => CourseDataProvider.GetAll();

        public bool Add(Course course) => CourseDataProvider.Add(course);

        public ValidationResult Validate(Course course) => CourseDataProvider.Validate(course);

        public bool Delete(int courseId) => CourseDataProvider.Delete(courseId);

        public bool Edit(Course course) => CourseDataProvider.Edit(course);

        public List<Course> Search(string searchText) => CourseDataProvider.Search(searchText);

        public PagedResult<Course> GetPaged(PagedRequest request) => CourseDataProvider.GetPaged(request);

        public Course? GetById(int id) => CourseDataProvider.GetById(id);
    }
}
