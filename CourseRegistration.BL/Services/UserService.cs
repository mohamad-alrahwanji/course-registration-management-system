using CourseRegistration.BL.Managers;
using CourseRegistration.Entities;
using Framework.Common;
using Framework.Common.Exceptions;
using Framework.Common.Pagination;
using Framework.Common.Results;
using Microsoft.AspNetCore.Identity;

namespace CourseRegistration.BL.Services
{
    public static class UserService
    {
        private readonly static UserManager _manager = new UserManager();

        private static readonly PasswordHasher<User> _passwordHasher = new();

        public static List<User> GetAll()
        {
            try
            {
                return _manager.GetAll();
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while retrieving users. Please refer to exception details.", ex);

                throw new BusinessException("An error occurred while retrieving users. Please contact the system administrator.", ex);
            }
        }
        public static TransactionResult Add(UserWithPassword userWithPassword)
        {
            try
            {
                ValidationResult validationResult = _manager.Validate(userWithPassword);

                if (!validationResult.IsSucceeded)
                {
                    return new TransactionResult
                    {
                        IsSucceeded = false,
                        Errors = validationResult.Validations
                    };
                }

                User user = new User
                {
                    Username = userWithPassword.Username,
                    FullName = userWithPassword.FullName,
                    Role = userWithPassword.Role,
                    IsActive = userWithPassword.IsActive
                };

                user.PasswordHash = _passwordHasher.HashPassword(user, userWithPassword.Password);

                return new TransactionResult
                {
                    IsSucceeded = _manager.Add(user)
                };
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while adding the user. Please refer to exception details.", ex);

                throw new BusinessException("An error occurred while adding the user. Please contact the system admin.", ex);
            }
        }

        public static TransactionResult Edit(UserWithPassword userWithPassword)
        {
            try
            {
                ValidationResult validationResult = _manager.Validate(userWithPassword);

                if (!validationResult.IsSucceeded)
                {
                    return new TransactionResult
                    {
                        IsSucceeded = false,
                        Errors = validationResult.Validations
                    };
                }

                User user = new User
                {
                    Id = userWithPassword.Id,
                    Username = userWithPassword.Username,
                    FullName = userWithPassword.FullName,
                    Role = userWithPassword.Role,
                    IsActive = userWithPassword.IsActive
                };

                bool changePassword = !string.IsNullOrWhiteSpace(userWithPassword.Password);

                if (changePassword)
                {
                    user.PasswordHash = _passwordHasher.HashPassword(user, userWithPassword.Password);
                }

                return new TransactionResult
                {
                    IsSucceeded = _manager.Edit(user, changePassword)
                };
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while editing the user. Please refer to exception details.", ex);

                throw new BusinessException("An error occurred while editing the user. Please contact the system admin.", ex);
            }
        }

        public static TransactionResult Delete(User user)
        {
            try
            {
                return new TransactionResult
                {
                    IsSucceeded = _manager.Delete(user)
                };
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while deleting the user. Please refer to exception details.", ex);

                throw new BusinessException("An error occurred while deleting the user. Please contact the system admin.", ex);
            }
        }

        public static List<User> Search(string searchText)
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
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while searching for users. Please refer to exception details.", ex);

                throw new BusinessException("An error occurred while searching for users. Please contact the system administrator.", ex);
            }
        }

        public static TransactionResult<User> Login(string username, string password)
        {
            try
            {
                ValidationResult validationResult = _manager.ValidateLogin(username);

                User? user = _manager.GetByUsername(username);

                if (user == null || _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password) == PasswordVerificationResult.Failed)
                {
                    return new TransactionResult<User>
                    {
                        IsSucceeded = false,
                        Errors = new List<ActionResult>
                        {
                            new ActionResult
                            {
                                Status = "0101",
                                Message = "Invalid username or password."
                            }
                        }
                    };
                }

                if (!validationResult.IsSucceeded)
                {
                    return new TransactionResult<User>
                    {
                        IsSucceeded = false,
                        Errors = validationResult.Validations
                    };
                }

                return new TransactionResult<User>
                {
                    IsSucceeded = true,
                    Data = user
                };
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while logging in. Please refer to exception details.", ex);

                throw new BusinessException("An error occurred while logging in. Please contact the system admin.", ex);
            }
        }

        public static PagedResult<User> GetPaged(PagedRequest request)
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
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while retrieving paginated users. Please refer to exception details.", ex);

                throw new BusinessException("An error occurred while retrieving paginated users. Please contact the system administrator.", ex);
            }
        }

        public static User? GetById(int id)
        {
            try
            {
                return _manager.GetById(id);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while retrieving the user. Please refer to exception details.", ex);

                throw new BusinessException("An error occurred while retrieving the user. Please contact the system administrator.", ex);
            }
        }
    }
}
