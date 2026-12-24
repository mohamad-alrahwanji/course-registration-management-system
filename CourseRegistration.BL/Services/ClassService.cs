using CourseRegistration.BL.Managers;
using CourseRegistration.Entities;
using Framework.Common;
using Framework.Common.Exceptions;
using Framework.Common.Pagination;
using Framework.Common.Results;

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

                throw new BusinessException("An error occurred while retrieving classes. Please contact the system administrator.", ex);
            }
        }

        public static TransactionResult Add(Class courseClass)
        {
            try
            {
                ValidationResult validationResult = _manager.Validate(courseClass);

                if (!validationResult.IsSucceeded)
                {
                    return new TransactionResult
                    {
                        IsSucceeded = false,
                        Errors = validationResult.Validations
                    };
                }

                return new TransactionResult
                {
                    IsSucceeded = _manager.Add(courseClass)
                };
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception,
                    "Exception occurred while adding the class. Please refer to exception details.", ex, courseClass);

                throw new BusinessException("An error occurred while adding the class. Please contact the system admin.", ex);
            }
        }

        public static TransactionResult Delete(Class courseClass)
        {
            try
            {
                return new TransactionResult
                {
                    IsSucceeded = _manager.Delete(courseClass)
                };
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, 
                    "Exception occurred while deleting the class. Please refer to exception details.", ex, courseClass);

                throw new BusinessException("An error occurred while deleting the class. Please contact the system admin.", ex);
            }
        }

        public static TransactionResult Edit(Class courseClass)
        {
            try
            {
                ValidationResult validationResult = _manager.Validate(courseClass);

                if (!validationResult.IsSucceeded)
                {
                    return new TransactionResult
                    {
                        IsSucceeded = false,
                        Errors = validationResult.Validations
                    };
                }

                return new TransactionResult
                {
                    IsSucceeded = _manager.Edit(courseClass)
                };
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, 
                    "Exception occurred while editing the class. Please refer to exception details.", ex, courseClass);

                throw new BusinessException("An error occurred while editing the class. Please contact the system admin.", ex);
            }
        }

        public static List<Class> Search(string searchText)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchText))
                {
                    return _manager.GetAll();
                }

                return _manager.Search(searchText.Trim());
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, 
                    "Exception occurred while searching for classes. Please refer to exception details.", ex);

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

                throw new BusinessException("An error occurred while retrieving active classes. Please contact the system administrator.", ex);
            }
        } 

        public static List<Class> SearchActive(string searchText) 
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchText))
                {
                    return _manager.GetActive();
                }

                return _manager.SearchActive(searchText.Trim());
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, 
                    "Exception occurred while searching for active classes. Please refer to exception details.", ex);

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

                throw new BusinessException("An error occurred while retrieving classes. Please contact the system administrator.", ex);
            }
        }

        public static PagedResult<Class> GetPaged(PagedRequest request)
        {
            try
            {
                if (request.PageNumber < 1)
                {
                    request.PageNumber = 1;
                }

                request.PageSize = Math.Clamp(request.PageSize, 1, 100);

                request.SearchText = request.SearchText?.Trim() ?? string.Empty;

                return _manager.GetPaged(request);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception,
                    "Exception occurred while retrieving paginated classes. Please refer to exception details.", ex);

                throw new BusinessException("An error occurred while retrieving classes. Please contact the system administrator.", ex);
            }
        }

        public static Class? GetById(int id)
        {
            try
            {
                return _manager.GetById(id);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception,
                    "Exception occurred while retrieving the class. Please refer to exception details.", ex, id);

                throw new BusinessException("An error occurred while retrieving the class. Please contact the system admin.", ex);
            }
        }

        public static PagedResult<Class> GetPagedAvailable(PagedRequest request, int studentId)
        {
            try
            {
                if (request.PageNumber < 1)
                {
                    request.PageNumber = 1;
                }

                request.PageSize = Math.Clamp(request.PageSize, 1, 100);

                request.SearchText = request.SearchText?.Trim() ?? string.Empty;

                return _manager.GetPagedAvailable(request, studentId);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception,
                    "Exception occurred while retrieving paginated classes. Please refer to exception details.", ex);

                throw new BusinessException("An error occurred while retrieving classes. Please contact the system administrator.", ex);
            }
        }
    }
}