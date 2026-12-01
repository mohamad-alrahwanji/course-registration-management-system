using CourseRegistration.BL.Managers;
using CourseRegistration.Entities;
using Framework.Common;
using Framework.Common.Exceptions;

namespace CourseRegistration.BL.Services
{
    public static class UserService
    {
        private readonly static UserManager _manager = new UserManager();

        public static List<User> GetAll() 
        {
            try
            {
                return _manager.GetAll();
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while retrieving users. Please refer to exception details.", ex);

                if (ex is BusinessException)
                    throw;

                throw new BusinessException("An error occurred while retrieving users. Please contact the system administrator.", ex);
            }
        } 
        public static bool Add(User user, string password) 
        {
            try
            {
                return _manager.Add(user, password);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while adding the user. Please refer to exception details.", ex);

                if (ex is BusinessException)
                    throw;

                throw new BusinessException("An error occurred while adding the user. Please contact the system administrator.", ex);
            }
        } 

        public static bool UsernameExists(string username) 
        {
            try
            {
                return _manager.UsernameExists(username);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, 
                    "Exception occurred while checking whether the username exists. Please refer to exception details.", ex);

                if (ex is BusinessException)
                    throw;

                throw new BusinessException("An error occurred while checking username availability. Please contact the system administrator.", ex);
            }
        } 

        public static bool Edit(User user, string newPassword) 
        {
            try
            {
                return _manager.Edit(user, newPassword);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while editing the user. Please refer to exception details.", ex);

                if (ex is BusinessException)
                    throw;

                throw new BusinessException("An error occurred while editing the user. Please contact the system administrator.", ex);
            }
        } 

        public static bool Delete(User user) 
        {
            try
            {
                return _manager.Delete(user);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while deleting the user. Please refer to exception details.", ex);

                if (ex is BusinessException)
                    throw;

                throw new BusinessException("An error occurred while deleting the user. Please contact the system administrator.", ex);
            }
        } 

        public static List<User> Search(string searchText) 
        {
            try
            {
                return _manager.Search(searchText);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while searching for users. Please refer to exception details.", ex);

                if (ex is BusinessException)
                    throw;

                throw new BusinessException("An error occurred while searching for users. Please contact the system administrator.", ex);
            }
        } 

        public static User Login(string username, string password) 
        {
            try
            {
                return _manager.Login(username, password);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while logging in. Please refer to exception details.", ex);

                if (ex is BusinessException)
                    throw;

                throw new BusinessException("An error occurred while logging in. Please contact the system administrator.", ex);
            }
        } 
    }
}
