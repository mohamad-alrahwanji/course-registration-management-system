using CourseRegistration.DAL.DataProviders;
using CourseRegistration.Entities;
using Framework.Common.Pagination;
using Framework.Common.Results;

namespace CourseRegistration.DAL.Repositories
{
    public class ClassRepository : RepositoryBase<Class>
    {
        public List<Class> GetAll() => ClassDataProvider.GetAll();

        public bool Add(Class courseClass) => ClassDataProvider.Add(courseClass);

        public ValidationResult Validate(Class courseClass) => ClassDataProvider.Validate(courseClass);

        public bool Delete(int classId) => ClassDataProvider.Delete(classId);

        public bool Edit(Class courseClass) => ClassDataProvider.Edit(courseClass);

        public List<Class> Search(string searchText) => ClassDataProvider.Search(searchText);

        public List<Class> GetActive() => ClassDataProvider.GetActive();

        public List<Class> SearchActive(string searchText) => ClassDataProvider.SearchActive(searchText);

        public List<Class> GetByCourseId(int courseId) => ClassDataProvider.GetByCourseId(courseId);

        public PagedResult<Class> GetPaged(PagedRequest request) => ClassDataProvider.GetPaged(request);

        public Class? GetById(int id) => ClassDataProvider.GetById(id);

        public PagedResult<Class> GetPagedAvailable(PagedRequest request, int studentId) => ClassDataProvider.GetPagedAvailable(request, studentId);
    }
}
