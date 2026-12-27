using CourseRegistration.DAL.Repositories;
using CourseRegistration.Entities;
using Framework.Common.Pagination;
using Framework.Common.Results;

namespace CourseRegistration.BL.Managers
{
    internal class RegistrationManager
    {
        private readonly RegistrationRepository _registrationRepository;

        internal RegistrationManager() => _registrationRepository = new RegistrationRepository();

        internal bool Add(Registration registration) => _registrationRepository.Add(registration);

        internal ValidationResult Validate(int studentId, int classId) => _registrationRepository.Validate(studentId, classId);

        internal List<Registration> GetByStudentId(int studentId) => _registrationRepository.GetByStudentId(studentId);

        internal bool Cancel(int registrationId) => _registrationRepository.Cancel(registrationId);

        internal List<Registration> GetActiveByStudentId(int studentId) => _registrationRepository.GetActiveByStudentId(studentId);

        internal List<RegistrationReport> GetByClassId(int classId) => _registrationRepository.GetByClassId(classId);

        internal PagedResult<Registration> GetPaged(PagedRequest request, int studentId) => _registrationRepository.GetPaged(request, studentId);
    }
}
