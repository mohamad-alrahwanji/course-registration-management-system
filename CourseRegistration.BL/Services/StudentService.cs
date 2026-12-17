using CourseRegistration.BL.Managers;
using CourseRegistration.Entities;
using Framework.Common;
using Framework.Common.Exceptions;
using Framework.Common.Pagination;
using Framework.Common.Results;
using Microsoft.AspNetCore.Identity;

namespace CourseRegistration.BL.Services
{
    public static class StudentService
    {
        private readonly static StudentManager _manager = new StudentManager();

        private static readonly UserManager _userManager = new();

        private static readonly PasswordHasher<User> _passwordHasher = new();

        public static List<Student> GetAll() 
        {
            try
            {
                return _manager.GetAll();
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while retrieving students. Please refer to exception details.", ex);

                throw new BusinessException("An error occurred while retrieving students. Please contact the system administrator.", ex);
            }
        }

        public static TransactionResult Add(UserWithPassword userWithPassword, Student student)
        {
            try
            {
                User user = new User
                {
                    Username = userWithPassword.Username,
                    FullName = userWithPassword.FullName,
                    Role = "Student",
                    IsActive = userWithPassword.IsActive
                };

                ValidationResult validationResult = _manager.Validate(user, student);

                if (!validationResult.IsSucceeded)
                {
                    return new TransactionResult
                    {
                        IsSucceeded = false,
                        Errors = validationResult.Validations
                    };
                }

                user.PasswordHash = _passwordHasher.HashPassword(user, userWithPassword.Password);

                return new TransactionResult
                {
                    IsSucceeded = _manager.Add(user, student)
                };
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while adding the student. Please refer to exception details.", ex);

                throw new BusinessException("An error occurred while adding the student. Please contact the system admin.", ex);
            }
        }

        public static List<Student> Search(string searchText) 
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
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while searching for students. Please refer to exception details.", ex);

                throw new BusinessException("An error occurred while searching for students. Please contact the system administrator.", ex);
            }
        }

        public static TransactionResult Delete(Student student)
        {
            try
            {
                return new TransactionResult
                {
                    IsSucceeded = _manager.Delete(student)
                };
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while deleting the student. Please refer to exception details.", ex);

                throw new BusinessException("An error occurred while deleting the student. Please contact the system admin.", ex);
            }
        }

        public static TransactionResult Edit(Student student, UserWithPassword userWithPassword)
        {
            try
            {
                User user = new User
                {
                    Id = userWithPassword.Id,
                    Username = userWithPassword.Username,
                    FullName = userWithPassword.FullName,
                    Role = "Student",
                    IsActive = userWithPassword.IsActive
                };

                ValidationResult validationResult = _manager.Validate(user, student);

                if (!validationResult.IsSucceeded)
                {
                    return new TransactionResult
                    {
                        IsSucceeded = false,
                        Errors = validationResult.Validations
                    };
                }

                bool passwordChanged = !string.IsNullOrWhiteSpace(userWithPassword.Password);

                if (passwordChanged)
                {
                    user.PasswordHash = _passwordHasher.HashPassword(user, userWithPassword.Password);
                }

                return new TransactionResult
                {
                    IsSucceeded = _manager.Edit(student, user, passwordChanged)
                };
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while editing the student. Please refer to exception details.", ex);

                throw new BusinessException("An error occurred while editing the student. Please contact the system admin.", ex);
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

                throw new BusinessException("An error occurred while retrieving the student. Please contact the system administrator.", ex);
            }
        }

        public static TransactionResult UpdateStudentProfile(Student student, string newPassword)
        {
            try
            {
                User user = new User
                {
                    Id = student.UserId,
                    Username = student.Username,
                    FullName = student.FullName
                };

                ValidationResult validationResult = _userManager.Validate(user);

                if (!validationResult.IsSucceeded)
                {
                    return new TransactionResult
                    {
                        IsSucceeded = false,
                        Errors = validationResult.Validations
                    };
                }

                string? passwordHash = null;

                if (!string.IsNullOrWhiteSpace(newPassword))
                {
                    passwordHash = _passwordHasher.HashPassword(user, newPassword);
                }

                return new TransactionResult
                {
                    IsSucceeded = _manager.UpdateStudentProfile(student, passwordHash)
                };
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while updating the student profile. Please refer to exception details.", ex);

                throw new BusinessException("An error occurred while updating your profile. Please contact the system admin.", ex);
            }
        }

        public static PagedResult<Student> GetPaged(PagedRequest request)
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
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while retrieving paginated students. Please refer to exception details.", ex);

                throw new BusinessException("An error occurred while retrieving paginated students. Please contact the system administrator.", ex);
            }
        }

        public static Student? GetById(int id)
        {
            try
            {
                return _manager.GetById(id);
            }
            catch (Exception ex)
            {
                LoggingHelper.LogError(LoggingTypes.Exception, "Exception occurred while retrieving the student. Please refer to exception details.", ex);

                throw new BusinessException("An error occurred while retrieving the student. Please contact the system administrator.", ex);
            }
        }
    }
}
