using CourseRegistration.DAL.Repositories;
using CourseRegistration.Entities;
using Framework.Common.Pagination;
using Framework.Common.Results;

namespace CourseRegistration.BL.Managers
{
    internal class UserManager
    {
        private readonly UserRepository _userRepository;

        internal UserManager()
        {
            _userRepository = new UserRepository();
        }

        internal List<User> GetAll() => _userRepository.GetAll();

        internal bool Add(User user) => _userRepository.Add(user);

        internal ValidationResult Validate(User user) => _userRepository.Validate(user);

        internal ValidationResult ValidateLogin(string username) => _userRepository.ValidateLogin(username);

        internal bool Edit(User user, bool changePassword) => _userRepository.Edit(user, changePassword);

        internal bool Delete(User user) => _userRepository.Delete(user.Id);

        internal List<User> Search(string searchText) => _userRepository.Search(searchText);

        internal User? GetByUsername(string username) => _userRepository.GetByUsername(username);

        internal PagedResult<User> GetPaged(PagedRequest request) => _userRepository.GetPaged(request);

        internal User? GetById(int id) => _userRepository.GetById(id);

    }
}
