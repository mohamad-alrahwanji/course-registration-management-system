using CourseRegistration.BL.Managers;
using CourseRegistration.Entities;
using Framework.Common;
using Framework.Common.Exceptions;

namespace CourseRegistration.BL.Services
{
    public static class StudentService
    {
        private readonly static StudentManager _manager = new StudentManager();

        public static List<Student> GetAll() 
        {
            try
            {
                return _manager.GetAll();
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while retrieving students. Please refer to exception details.", ex);

                if (ex is BusinessException)
                    throw;

                throw new BusinessException("An error occurred while retrieving students. Please contact the system administrator.", ex);
            }
        } 

        public static bool Add(User user, Student student, string password, string confirmedPassword) 
        {
            try
            {
                return _manager.Add(user, student, password, confirmedPassword);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while adding the student. Please refer to exception details.", ex);

                if (ex is BusinessException)
                    throw;

                throw new BusinessException("An error occurred while adding the student. Please contact the system administrator.", ex);
            }
        } 

        public static List<Student> Search(string searchText) 
        {
            try
            {
                return _manager.Search(searchText);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while searching for students. Please refer to exception details.", ex);

                if (ex is BusinessException)
                    throw;

                throw new BusinessException("An error occurred while searching for students. Please contact the system administrator.", ex);
            }
        } 

        public static bool Delete(Student student) 
        {
            try
            {
                return _manager.Delete(student);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while deleting the student. Please refer to exception details.", ex);

                if (ex is BusinessException)
                    throw;

                throw new BusinessException("An error occurred while deleting the student. Please contact the system administrator.", ex);
            }
        } 

        public static bool Edit(Student student, User user, string newPassword) 
        {
            try
            {
                return _manager.Edit(student, user, newPassword);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while editing the student. Please refer to exception details.", ex);

                if (ex is BusinessException)
                    throw;

                throw new BusinessException("An error occurred while editing the student. Please contact the system administrator.", ex);
            }
        } 

        public static Student GetByUserId(int userId) 
        {
            try
            {
                return _manager.GetByUserId(userId);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, 
                    "Exception occurred while retrieving the student by user ID. Please refer to exception details.", ex);

                if (ex is BusinessException)
                    throw;

                throw new BusinessException("An error occurred while retrieving the student. Please contact the system administrator.", ex);
            }
        } 

        public static bool UpdateStudentProfile(Student student, string newPassword) 
        {
            try
            {
                return _manager.UpdateStudentProfile(student, newPassword);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, 
                    "Exception occurred while updating the student profile. Please refer to exception details.", ex);

                if (ex is BusinessException)
                    throw;

                throw new BusinessException("An error occurred while updating your profile. Please contact the system administrator.", ex);
            }
        } 
    }
}
