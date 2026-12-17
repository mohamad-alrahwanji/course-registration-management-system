using CourseRegistration.DAL.Repositories;
using CourseRegistration.Entities;
using Framework.Common.Pagination;
using Framework.Common.Results;

namespace CourseRegistration.BL.Managers
{
    internal class StudentManager
    {
        private readonly StudentRepository _studentRepository;
        internal StudentManager()
        {
            _studentRepository = new StudentRepository();
        }

        internal List<Student> GetAll() => _studentRepository.GetAll();

        internal bool Add(User user, Student student) => _studentRepository.Add(user, student);

        internal ValidationResult Validate(User user, Student student) => _studentRepository.Validate(user, student);

        internal List<Student> Search(string searchText) => _studentRepository.Search(searchText);

        internal bool Delete(Student student) => _studentRepository.Delete(student.Id, student.UserId);

        internal bool Edit(Student student, User user, bool passwordChanged) => _studentRepository.Edit(user, student, passwordChanged);

        internal Student GetByUserId(int userId) => _studentRepository.GetByUserId(userId);

        internal bool UpdateStudentProfile(Student student, string? passwordHash) => _studentRepository.UpdateStudentProfile(student, passwordHash);

        internal PagedResult<Student> GetPaged(PagedRequest request) => _studentRepository.GetPaged(request);

        internal Student? GetById(int id) => _studentRepository.GetById(id);
    }
}
