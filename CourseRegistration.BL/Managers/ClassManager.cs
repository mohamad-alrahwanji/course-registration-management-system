using CourseRegistration.DAL.Repositories;
using CourseRegistration.Entities;
using Framework.Common.Pagination;
using Framework.Common.Results;

namespace CourseRegistration.BL.Managers
{
    internal class ClassManager
    {
        private readonly ClassRepository _classRepository;
        internal ClassManager()
        {
            _classRepository = new ClassRepository();
        }
        
        internal List<Class> GetAll() => _classRepository.GetAll();

        internal bool Add(Class courseClass) => _classRepository.Add(courseClass);

        internal ValidationResult Validate(Class courseClass) => _classRepository.Validate(courseClass);

        internal bool Delete(Class courseClass) => _classRepository.Delete(courseClass.Id);

        internal bool Edit(Class courseClass) => _classRepository.Edit(courseClass);

        internal List<Class> Search(string searchText) => _classRepository.Search(searchText);

        internal List<Class> GetActive() => _classRepository.GetActive();

        internal List<Class> SearchActive(string searchText) => _classRepository.SearchActive(searchText);

        internal List<Class> GetByCourseId(int courseId) => _classRepository.GetByCourseId(courseId);

        internal PagedResult<Class> GetPaged(PagedRequest request) => _classRepository.GetPaged(request);

        internal Class? GetById(int id) => _classRepository.GetById(id);

        internal PagedResult<Class> GetPagedAvailable(PagedRequest request, int studentId) => _classRepository.GetPagedAvailable(request, studentId);
    }
}
