using CourseRegistration.Entities;
using CourseRegistration.DAL.Repositories;
using Framework.Common.Results;

namespace CourseRegistration.BL.Managers
{
    internal class RegistrationManager
    {
        private readonly RegistrationRepository _registrationRepository;

        internal RegistrationManager()
        {
            _registrationRepository = new RegistrationRepository();
        }

        internal bool Add(Registration registration) => _registrationRepository.Add(registration);

        internal ValidationResult Validate(int studentId, int classId) => _registrationRepository.Validate(studentId, classId);

        internal List<Registration> GetByStudentId(int studentId)
        {
            return _registrationRepository.GetByStudentId(studentId);
        }

        internal bool Cancel(int registrationId)
        {
            return _registrationRepository.Cancel(registrationId);
        }

        internal List<Registration> GetActiveByStudentId(int studentId)
        {
            return _registrationRepository.GetActiveByStudentId(studentId);
        }

        internal List<RegistrationReport> GetByClassId(int classId)
        {
            return _registrationRepository.GetByClassId(classId);
        }
    }
}
