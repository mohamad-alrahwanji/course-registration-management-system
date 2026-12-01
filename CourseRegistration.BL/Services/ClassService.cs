using CourseRegistration.BL.Managers;
using CourseRegistration.Entities;
using Framework.Common;
using Framework.Common.Exceptions;

namespace CourseRegistration.BL.Services
{
    public static class ClassService
    {
        private readonly static ClassManager _manager = new ClassManager();

        public static List<Class> GetAll() 
        {
            try
            {
               return _manager.GetAll();
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, 
                    "Exception occurred while retrieving classes. Please refer to exception details.", ex);

                if (ex is BusinessException)
                    throw;

                throw new BusinessException("An error occurred while retrieving classes. Please contact the system administrator.", ex);
            }
        } 

        public static bool Add(Class courseClass) 
        {
            try
            {
                return _manager.Add(courseClass);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, 
                    "Exception occurred while adding the class. Please refer to exception details.", ex, courseClass);

                if (ex is BusinessException) throw;

                throw new BusinessException("An error occurred while adding the class. Please contact the system administrator.", ex);
            }
        }

        public static bool Delete(Class courseClass) 
        {
            try
            {
                return _manager.Delete(courseClass);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, 
                    "Exception occurred while deleting the class. Please refer to exception details.", ex, courseClass);

                if (ex is BusinessException)
                    throw;

                throw new BusinessException("An error occurred while deleting the class. Please contact the system administrator.", ex);
            }
        }

        public static bool Edit(Class courseClass)
        {
            try
            {
                return _manager.Edit(courseClass);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, 
                    "Exception occurred while editing the class. Please refer to exception details.", ex, courseClass);

                if (ex is BusinessException)
                    throw;

                throw new BusinessException("An error occurred while editing the class. Please contact the system administrator.", ex);
            }
        }

        public static List<Class> Search(string searchText)
        {
            try
            {
                return _manager.Search(searchText);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, 
                    "Exception occurred while searching for classes. Please refer to exception details.", ex);

                if (ex is BusinessException)
                    throw;

                throw new BusinessException("An error occurred while searching for classes. Please contact the system administrator.", ex);
            }
        }

        public static List<Class> GetActive() 
        {
            try
            {
                return _manager.GetActive();
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, 
                    "Exception occurred while retrieving active classes. Please refer to exception details.", ex);

                if (ex is BusinessException)
                    throw;

                throw new BusinessException("An error occurred while retrieving active classes. Please contact the system administrator.", ex);
            }
        } 

        public static bool IsAvailable(int classId) 
        {
            try
            {
                return _manager.IsAvailable(classId);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, 
                    "Exception occurred while checking class availability. Please refer to exception details.", ex, classId);

                if (ex is BusinessException)
                    throw;

                throw new BusinessException("An error occurred while checking class availability. Please contact the system administrator.", ex);
            }
        } 

        public static List<Class> SearchActive(string searchText) 
        {
            try
            {
                return _manager.SearchActive(searchText);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, 
                    "Exception occurred while searching for active classes. Please refer to exception details.", ex);

                if (ex is BusinessException)
                    throw;

                throw new BusinessException("An error occurred while searching for active classes. Please contact the system administrator.", ex);
            }
        } 

        public static List<Class> GetByCourseId(int courseId) 
        {
            try
            {
                return _manager.GetByCourseId(courseId);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, 
                    "Exception occurred while retrieving classes by course ID. Please refer to exception details.", ex, courseId);

                if (ex is BusinessException)
                    throw;

                throw new BusinessException("An error occurred while retrieving classes. Please contact the system administrator.", ex);
            }
        } 

    }
}
