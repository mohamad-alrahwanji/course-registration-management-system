using CourseRegistration.DAL.DataProviders;
using CourseRegistration.Entities;
using Framework.Common.Pagination;
using Framework.Common.Results;

namespace CourseRegistration.DAL.Repositories
{
    public class UserRepository : RepositoryBase<User>
    {
        public List<User> GetAll() => UserDataProvider.GetAll();

        public bool Add(User user) => UserDataProvider.Add(user);

        public ValidationResult Validate(User user) => UserDataProvider.Validate(user);

        public ValidationResult ValidateLogin(string username) => UserDataProvider.ValidateLogin(username);

        public bool Edit(User user, bool passwordChanged) => UserDataProvider.Edit(user, passwordChanged);

        public bool Delete(int userId) => UserDataProvider.Delete(userId);

        public List<User> Search(string searchText) => UserDataProvider.Search(searchText);

        public User? GetByUsername(string username) => UserDataProvider.GetByUsername(username);

        public PagedResult<User> GetPaged(PagedRequest request) => UserDataProvider.GetPaged(request);

        public User? GetById(int id) => UserDataProvider.GetById(id);
    }
}