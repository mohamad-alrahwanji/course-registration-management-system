using CourseRegistration.BL.Managers;
using CourseRegistration.Entities;
using Framework.Common;
using Framework.Common.Exceptions;

namespace CourseRegistration.BL.Services
{
    public static class CourseService
    {
        private readonly static CourseManager _manager = new CourseManager();

        public static List<Course> GetAll() 
        {
            try
            {
                return _manager.GetAll();
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while retrieving courses. Please refer to exception details.", ex);

                if (ex is BusinessException)
                    throw;

                throw new BusinessException("An error occurred while retrieving courses. Please contact the system administrator.", ex);
            }
        } 

        public static bool Add(Course course) 
        {
            try
            {
                return _manager.Add(course);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while adding the course. Please refer to exception details.", ex, course);

                if (ex is BusinessException)
                    throw;

                throw new BusinessException("An error occurred while adding the course. Please contact the system administrator.", ex);
            }
        } 

        public static bool Delete(Course course) 
        {
            try
            {
                return _manager.Delete(course);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while deleting the course. Please refer to exception details.", ex, course);

                if (ex is BusinessException)
                    throw;

                throw new BusinessException("An error occurred while deleting the course. Please contact the system administrator.", ex);
            }
        } 

        public static bool Edit(Course course) 
        {
            try
            {
                return _manager.Edit(course);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while editing the course. Please refer to exception details.", ex, course);

                if (ex is BusinessException)
                    throw;

                throw new BusinessException("An error occurred while editing the course. Please contact the system administrator.", ex);
            }
        } 

        public static List<Course> Search(string searchText) 
        {
            try
            {
                return _manager.Search(searchText);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while searching for courses. Please refer to exception details.", ex);

                if (ex is BusinessException)
                    throw;

                throw new BusinessException("An error occurred while searching for courses. Please contact the system administrator.", ex);
            }
        } 
    }
}
