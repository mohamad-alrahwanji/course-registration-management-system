using CourseRegistration.BL.Managers;
using CourseRegistration.Entities;
using Framework.Common;
using Framework.Common.Exceptions;
using Framework.Common.Pagination;
using Framework.Common.Results;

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

                throw new BusinessException("An error occurred while retrieving courses. Please contact the system administrator.", ex);
            }
        }

        public static TransactionResult Add(Course course)
        {
            try
            {
                ValidationResult validationResult = _manager.Validate(course);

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
                    IsSucceeded = _manager.Add(course)
                };
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while adding the course. Please refer to exception details.", ex, course);

                throw new BusinessException("An error occurred while adding the course. Please contact the system admin.", ex);
            }
        }

        public static TransactionResult Delete(Course course)
        {
            try
            {
                return new TransactionResult
                {
                    IsSucceeded = _manager.Delete(course)
                };
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while deleting the course. Please refer to exception details.", ex, course);

                throw new BusinessException("An error occurred while deleting the course. Please contact the system admin.", ex);
            }
        }

        public static TransactionResult Edit(Course course)
        {
            try
            {
                ValidationResult validationResult = _manager.Validate(course);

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
                    IsSucceeded = _manager.Edit(course)
                };
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while editing the course. Please refer to exception details.", ex, course);

                throw new BusinessException("An error occurred while editing the course. Please contact the system admin.", ex);
            }
        }

        public static List<Course> Search(string searchText)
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
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while searching for courses. Please refer to exception details.", ex);

                throw new BusinessException("An error occurred while searching for courses. Please contact the system administrator.", ex);
            }
        }

        public static PagedResult<Course> GetPaged(PagedRequest request)
        {
            try
            {
                if (request.PageNumber < 1)
                {
                    request.PageNumber = 1;
                }

                if (request.PageSize < 1 || request.PageSize > 100)
                {
                    request.PageSize = 10;
                }

                request.SearchText = request.SearchText?.Trim() ?? string.Empty;

                return _manager.GetPaged(request);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while retrieving paginated courses. Please refer to exception details.", ex);

                throw new BusinessException("An error occurred while retrieving paginated courses. Please contact the system administrator.", ex);
            }
        }

        public static Course? GetById(int id)
        {
            try
            {
                return _manager.GetById(id);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while retrieving the course. Please refer to exception details.", ex);

                throw new BusinessException("An error occurred while retrieving the course. Please contact the system administrator.", ex);
            }
        }
    }
}
