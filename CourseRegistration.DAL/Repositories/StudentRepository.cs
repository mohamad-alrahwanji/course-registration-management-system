using CourseRegistration.Entities;
using CourseRegistration.DAL.DataProviders;
using Framework.Common.Results;
using Framework.Common.Pagination;

namespace CourseRegistration.DAL.Repositories
{
    public class StudentRepository : RepositoryBase<Student>
    {
        public List<Student> GetAll() => StudentDataProvider.GetAll();

        public bool Add(User user, Student student) => StudentDataProvider.Add(user, student);

        public ValidationResult Validate(User user, Student student) => StudentDataProvider.Validate(user, student);

        public List<Student> Search(string searchText) => StudentDataProvider.Search(searchText);

        public bool Delete(int studentId, int userId) => StudentDataProvider.Delete(studentId, userId);

        public bool Edit(User user, Student student, bool passwordChanged) => StudentDataProvider.Edit(user, student, passwordChanged);

        public Student GetByUserId(int userId) => StudentDataProvider.GetByUserId(userId);

        public bool UpdateStudentProfile(Student student, string? passwordHash) => StudentDataProvider.UpdateStudentProfile(student, passwordHash);

        public PagedResult<Student> GetPaged(PagedRequest request) => StudentDataProvider.GetPaged(request);

        public Student? GetById(int id) => StudentDataProvider.GetById(id);
    }
}
