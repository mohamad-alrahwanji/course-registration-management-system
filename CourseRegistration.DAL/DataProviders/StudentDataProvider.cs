using CourseRegistration.Entities;
using Framework.Common;
using Framework.Common.Exceptions;
using Framework.Common.Pagination;
using Framework.Common.Results;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CourseRegistration.DAL.DataProviders
{
    internal static class StudentDataProvider
    {
        internal static List<Student> GetAll()
        {
            try
            {
                List<Student> students = new List<Student>();

                using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
                connection.Open();

                using SqlCommand command = new("Select Students.Id, Students.UserId, Students.StudentNumber, Users.FullName, Users.Username, " +
                    "Students.Email, Students.Phone, Users.IsActive From Students Inner Join Users On Students.UserId = Users.Id", connection);

                using SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Student student = new Student
                    {
                        Id = (int)reader["Id"],
                        UserId = (int)reader["UserId"],
                        StudentNumber = (string)reader["StudentNumber"],
                        FullName = (string)reader["FullName"],
                        Email = (string)reader["Email"],
                        Phone = (string)reader["Phone"],
                        IsActive = (bool)reader["IsActive"],
                        Username = (string)reader["Username"]
                    };
                    students.Add(student);
                }

                return students;
            }
            catch (Exception ex)
            {
                throw new DataProviderException("SQL error occurred while retrieving students. Please refer to exception details.", ex);
            }
        }

        internal static bool Add(User user, Student student)
        {
            try
            {
                using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
                connection.Open();

                using SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    using SqlCommand userCommand = new("Insert Into Users (Username, PasswordHash, FullName, Role, IsActive) Output Inserted.Id " +
                        "Values (@Username, @PasswordHash, @FullName, @Role, @IsActive)", connection, transaction);

                    userCommand.Parameters.AddWithValue("@Username", user.Username);
                    userCommand.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
                    userCommand.Parameters.AddWithValue("@FullName", user.FullName);
                    userCommand.Parameters.AddWithValue("@Role", user.Role);
                    userCommand.Parameters.AddWithValue("@IsActive", user.IsActive);

                    int userId = Convert.ToInt32(userCommand.ExecuteScalar());

                    using SqlCommand studentCommand = new("Insert Into Students (UserId, StudentNumber, Email, Phone) " +
                        "Values (@UserId, @StudentNumber, @Email, @Phone)", connection, transaction);

                    studentCommand.Parameters.AddWithValue("@UserId", userId);
                    studentCommand.Parameters.AddWithValue("@StudentNumber", student.StudentNumber);
                    studentCommand.Parameters.AddWithValue("@Email", student.Email);
                    studentCommand.Parameters.AddWithValue("@Phone", student.Phone);

                    int affectedRows = studentCommand.ExecuteNonQuery();

                    if (affectedRows != 1)
                    {
                        transaction.Rollback();
                        return false;
                    }

                    transaction.Commit();
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
            catch (Exception ex)
            {
                throw new DataProviderException("SQL error occurred while adding the student. Please refer to exception details.", ex);
            }
        }

        internal static ValidationResult Validate(User user, Student student)
        {
            try
            {
                using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
                connection.Open();

                using SqlCommand command = new("SP_StudentValidate", connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@StudentId", student.Id);
                command.Parameters.AddWithValue("@UserId", user.Id);
                command.Parameters.AddWithValue("@Email", student.Email);
                command.Parameters.AddWithValue("@Username", user.Username);
                command.Parameters.AddWithValue("@StudentNumber", student.StudentNumber);

                SqlParameter flagParameter = new("@FlagNo", SqlDbType.NVarChar, 50);
                flagParameter.Direction = ParameterDirection.Output;
                command.Parameters.Add(flagParameter);

                command.ExecuteNonQuery();

                return SQLServerHelper.GetValidationResult(flagParameter, connection);
            }
            catch (Exception ex)
            {
                throw new DataProviderException("SQL error occurred while validating the student. Please refer to exception details.", ex);
            }
        }

        internal static List<Student> Search(string searchText)
        {
            try
            {
                List<Student> students = new List<Student>();

                using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
                connection.Open();

                using SqlCommand command = new("Select Students.Id, Students.UserId, Students.StudentNumber, Users.FullName, Users.Username, " +
                    "Students.Email, Students.Phone, Users.IsActive From Students Inner Join Users On Students.UserId = Users.Id " +
                    "Where Students.StudentNumber Like @Search Or Users.FullName Like @Search Or Students.Email Like @Search " +
                    "Or Students.Phone Like @Search Or Users.Username Like @Search", connection);

                command.Parameters.AddWithValue("@Search", $"%{searchText}%");
                using SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Student student = new Student
                    {
                        Id = (int)reader["Id"],
                        UserId = (int)reader["UserId"],
                        StudentNumber = (string)reader["StudentNumber"],
                        FullName = (string)reader["FullName"],
                        Email = (string)reader["Email"],
                        Phone = (string)reader["Phone"],
                        IsActive = (bool)reader["IsActive"],
                        Username = (string)reader["Username"]
                    };
                    students.Add(student);
                }

                return students;
            }
            catch (Exception ex)
            {
                throw new DataProviderException("SQL error occurred while searching for students. Please refer to exception details.", ex);
            }
        }

        internal static bool Delete(int studentId, int userId)
        {
            try
            {
                using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
                connection.Open();

                using SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    using SqlCommand registrationCommand = new("Delete From Registrations Where StudentId = @StudentId", connection, transaction);

                    registrationCommand.Parameters.AddWithValue("@StudentId", studentId);

                    registrationCommand.ExecuteNonQuery();

                    using SqlCommand studentCommand = new("Delete From Students Where Id = @StudentId And UserId = @UserId", connection, transaction);

                    studentCommand.Parameters.AddWithValue("@StudentId", studentId);
                    studentCommand.Parameters.AddWithValue("@UserId", userId);

                    int studentDeleted = studentCommand.ExecuteNonQuery();

                    if (studentDeleted != 1)
                    {
                        transaction.Rollback();
                        return false;
                    }

                    using SqlCommand userCommand = new("Delete From Users Where Id = @UserId", connection, transaction);

                    userCommand.Parameters.AddWithValue("@UserId", userId);

                    int userDeleted = userCommand.ExecuteNonQuery();

                    if (userDeleted != 1)
                    {
                        transaction.Rollback();
                        return false;
                    }

                    transaction.Commit();
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
            catch (Exception ex)
            {
                throw new DataProviderException("SQL error occurred while deleting the student. Please refer to exception details.", ex);
            }
        }

        internal static bool Edit(User user, Student student, bool passwordChanged)
        {
            try
            {
                using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
                connection.Open();

                using SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    using SqlCommand studentCommand = new("Update Students Set UserId = @UserId, StudentNumber = @StudentNumber, Email = @Email, Phone = @Phone " +
                        "Where Id = @Id And UserId = @UserId", connection, transaction);

                    studentCommand.Parameters.AddWithValue("@UserId", student.UserId);
                    studentCommand.Parameters.AddWithValue("@StudentNumber", student.StudentNumber);
                    studentCommand.Parameters.AddWithValue("@Email", student.Email);
                    studentCommand.Parameters.AddWithValue("@Phone", student.Phone);
                    studentCommand.Parameters.AddWithValue("@Id", student.Id);

                    bool studentEdited = studentCommand.ExecuteNonQuery() == 1;

                    if (!studentEdited)
                    {
                        transaction.Rollback();
                        return false;
                    }

                    string userSql = "Update Users Set Username = @Username, FullName = @FullName, Role = @Role, IsActive = @IsActive";

                    if (passwordChanged)
                    {
                        userSql += ", PasswordHash = @PasswordHash";
                    }

                    userSql += " Where Id = @Id";

                    using SqlCommand userCommand = new(userSql, connection, transaction);

                    userCommand.Parameters.AddWithValue("@Username", user.Username);
                    userCommand.Parameters.AddWithValue("@FullName", user.FullName);
                    userCommand.Parameters.AddWithValue("@Role", user.Role);
                    userCommand.Parameters.AddWithValue("@IsActive", user.IsActive);
                    userCommand.Parameters.AddWithValue("@Id", student.UserId);

                    if (passwordChanged)
                    {
                        userCommand.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
                    }

                    bool userEdited = userCommand.ExecuteNonQuery() == 1;

                    if (!userEdited)
                    {
                        transaction.Rollback();
                        return false;
                    }

                    transaction.Commit();
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
            catch (Exception ex)
            {
                throw new DataProviderException("SQL error occurred while editing the student. Please refer to exception details.", ex);
            }
        }

        internal static Student GetByUserId(int userId)
        {
            try
            {
                using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
                connection.Open();

                using SqlCommand command = new("Select Students.Id, Students.UserId, Students.StudentNumber, Students.Email, Students.Phone, " +
                    "Users.Username, Users.FullName, Users.IsActive From Students Inner Join Users on Students.UserId = Users.Id " +
                    "Where Students.UserId = @UserId", connection);

                command.Parameters.AddWithValue("@UserId", userId);

                using SqlDataReader reader = command.ExecuteReader();
                reader.Read();

                Student student = new Student
                {
                    Id = (int)reader["Id"],
                    UserId = (int)reader["UserId"],
                    StudentNumber = (string)reader["StudentNumber"],
                    Email = (string)reader["Email"],
                    Phone = (string)reader["Phone"],
                    Username = (string)reader["Username"],
                    FullName = (string)reader["FullName"],
                    IsActive = (bool)reader["IsActive"]
                };

                return student;
            }
            catch (Exception ex)
            {
                throw new DataProviderException("SQL error occurred while retrieving the student by user ID. Please refer to exception details.", ex);
            }
        }

        internal static bool UpdateStudentProfile(Student student, string? passwordHash)
        {
            try
            {
                using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
                connection.Open();

                using SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    string userCommandSql = "Update Users Set Username = @Username, FullName = @FullName";

                    if (!string.IsNullOrWhiteSpace(passwordHash))
                    {
                        userCommandSql += ", PasswordHash = @PasswordHash";
                    }

                    userCommandSql += " Where Id = @Id";

                    using SqlCommand userCommand = new(userCommandSql, connection, transaction);

                    userCommand.Parameters.AddWithValue("@Username", student.Username);
                    userCommand.Parameters.AddWithValue("@FullName", student.FullName);
                    userCommand.Parameters.AddWithValue("@Id", student.UserId);

                    if (!string.IsNullOrWhiteSpace(passwordHash))
                    {
                        userCommand.Parameters.AddWithValue("@PasswordHash", passwordHash);
                    }

                    bool userEdited = userCommand.ExecuteNonQuery() == 1;

                    if (!userEdited)
                    {
                        transaction.Rollback();
                        return false;
                    }

                    using SqlCommand studentCommand = new("Update Students Set Phone = @Phone Where Id = @Id", connection, transaction);

                    studentCommand.Parameters.AddWithValue("@Phone", student.Phone);
                    studentCommand.Parameters.AddWithValue("@Id", student.Id);

                    bool studentEdited = studentCommand.ExecuteNonQuery() == 1;

                    if (!studentEdited)
                    {
                        transaction.Rollback();
                        return false;
                    }

                    transaction.Commit();
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
            catch (Exception ex)
            {
                throw new DataProviderException("SQL error occurred while updating the student profile. Please refer to exception details.", ex);
            }
        }

        internal static PagedResult<Student> GetPaged(PagedRequest request)
        {
            try
            {
                PagedResult<Student> result = new();

                string sortColumn = request.ColumnToSort switch
                {
                    "Id" => "Students.Id",
                    "StudentNumber" => "Students.StudentNumber",
                    "FullName" => "Users.FullName",
                    "Username" => "Users.Username",
                    "Email" => "Students.Email",
                    "Phone" => "Students.Phone",
                    "IsActive" => "Users.IsActive",
                    _ => "Students.Id"
                };

                string sortDirection = request.SortDescending ? "Desc" : "Asc";

                int offset = (request.PageNumber - 1) * request.PageSize;

                using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
                connection.Open();

                string orderBy = $"{sortColumn} {sortDirection}";

                if (sortColumn != "Students.Id")
                {
                    orderBy += ", Students.Id ASC";
                }

                using SqlCommand command = new("Select Count(*) From Students Inner Join Users On Students.UserId = Users.Id " +
                    "Where Students.StudentNumber Like @Search Or Users.FullName Like @Search Or Students.Email Like @Search " +
                    "Or Students.Phone Like @Search Or Users.Username Like @Search; " +
                    "Select Students.Id, Students.UserId, Students.StudentNumber, Users.FullName, Users.Username, Students.Email, Students.Phone, " +
                    "Users.IsActive From Students Inner Join Users On Students.UserId = Users.Id " +
                    "Where Students.StudentNumber Like @Search Or Users.FullName Like @Search Or Students.Email Like @Search " +
                    "Or Students.Phone Like @Search Or Users.Username Like @Search " +
                    $"Order By {orderBy} Offset @Offset Rows Fetch Next @PageSize Rows Only;", connection);

                command.Parameters.AddWithValue("@Search", $"%{request.SearchText}%");
                command.Parameters.AddWithValue("@Offset", offset);
                command.Parameters.AddWithValue("@PageSize", request.PageSize);

                using SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    result.TotalCount = reader.GetInt32(0);
                }

                reader.NextResult();

                while (reader.Read())
                {
                    Student student = new Student
                    {
                        Id = (int)reader["Id"],
                        UserId = (int)reader["UserId"],
                        StudentNumber = (string)reader["StudentNumber"],
                        FullName = (string)reader["FullName"],
                        Email = (string)reader["Email"],
                        Phone = (string)reader["Phone"],
                        IsActive = (bool)reader["IsActive"],
                        Username = (string)reader["Username"]
                    };

                    result.Items.Add(student);
                }

                return result;
            }
            catch (Exception ex)
            {
                throw new DataProviderException("SQL error occurred while retrieving paginated students. Please refer to exception details.", ex);
            }
        }

        internal static Student? GetById(int id)
        {
            try
            {
                using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
                connection.Open();

                using SqlCommand command = new("Select Students.Id, Students.UserId, Students.StudentNumber, Users.FullName, Users.Username, " +
                    "Students.Email, Students.Phone, Users.IsActive From Students Inner Join Users On Students.UserId = Users.Id " +
                    "Where Students.Id = @Id", connection);

                command.Parameters.AddWithValue("@Id", id);

                using SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    Student student = new Student
                    {
                        Id = (int)reader["Id"],
                        UserId = (int)reader["UserId"],
                        StudentNumber = (string)reader["StudentNumber"],
                        FullName = (string)reader["FullName"],
                        Email = (string)reader["Email"],
                        Phone = (string)reader["Phone"],
                        IsActive = (bool)reader["IsActive"],
                        Username = (string)reader["Username"]
                    };

                    return student;
                }

                return null;
            }
            catch (Exception ex)
            {
                throw new DataProviderException("SQL error occurred while retrieving the student. Please refer to exception details.", ex);
            }
        }
    }
}
