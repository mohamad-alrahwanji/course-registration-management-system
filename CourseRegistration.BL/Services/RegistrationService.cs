using CourseRegistration.BL.Managers;
using CourseRegistration.Entities;
using Framework.Common;
using Framework.Common.Exceptions;

namespace CourseRegistration.BL.Services
{
    public static class RegistrationService
    {
        private readonly static RegistrationManager _manager = new RegistrationManager();

        public static bool Add(Registration registration) 
        {
            try
            {
                return _manager.Add(registration);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, 
                    "Exception occurred while adding the registration. Please refer to exception details.", ex);

                if (ex is BusinessException)
                    throw;

                throw new BusinessException("An error occurred while adding the registration. Please contact the system administrator.", ex);
            }
        } 

        public static List<Registration> GetByStudentId(int studentId) 
        {
            try
            {
                return _manager.GetByStudentId(studentId);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, 
                    "Exception occurred while retrieving registrations by student ID. Please refer to exception details.", ex);

                if (ex is BusinessException)
                    throw;

                throw new BusinessException("An error occurred while retrieving registrations. Please contact the system administrator.", ex);
            }
        }

        public static bool Cancel(int registrationId) 
        {
            try
            {
                return _manager.Cancel(registrationId);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, 
                    "Exception occurred while cancelling the registration. Please refer to exception details.", ex, registrationId);

                if (ex is BusinessException)
                    throw;

                throw new BusinessException("An error occurred while cancelling the registration. Please contact the system administrator.", ex);
            }
        } 

        public static List<Registration> GetActiveByStudentId(int studentId) 
        {
            try
            {
                return _manager.GetActiveByStudentId(studentId);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, 
                    "Exception occurred while retrieving active registrations by student ID. Please refer to exception details.", ex);

                if (ex is BusinessException)
                    throw;

                throw new BusinessException("An error occurred while retrieving active registrations. Please contact the system administrator.", ex);
            }
        } 

        public static List<RegistrationReport> GetByClassId(int classId) 
        {
            try
            {
                return _manager.GetByClassId(classId);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, 
                    "Exception occurred while retrieving registrations by class ID. Please refer to exception details.", ex, classId);

                if (ex is BusinessException)
                    throw;

                throw new BusinessException("An error occurred while retrieving class registrations. Please contact the system administrator.", ex);
            }
        } 
    }
}
