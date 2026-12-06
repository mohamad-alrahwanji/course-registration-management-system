using CourseRegistration.Entities;
using Framework.Common;
using Framework.Common.Exceptions;
using Microsoft.Data.SqlClient;
using Framework.Common.Results;
using System.Data;

namespace CourseRegistration.DAL.DataProviders
{
    internal static class UserDataProvider
    {
        internal static List<User> GetAll()
        {
            try
            {
                List<User> users = new List<User>();

                using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
                connection.Open();

                using SqlCommand command = new("Select Id, Username, FullName, Role, IsActive From Users", connection);
                using SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    User user = new User
                    {
                        Id = (int)reader["Id"],
                        Username = (string)reader["Username"],
                        FullName = (string)reader["FullName"],
                        Role = (string)reader["Role"],
                        IsActive = (bool)reader["IsActive"]
                    };

                    users.Add(user);
                }

                return users;
            }
            catch (Exception ex)
            {
                throw new DataProviderException("SQL error occurred while retrieving users. Please refer to exception details.", ex);
            }
        }

        internal static bool Add(User user)
        {
            try
            {
                using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
                connection.Open();

                using SqlCommand command = new("Insert into Users (Username, FullName, PasswordHash, Role, IsActive) " +
                    "Values(@Username, @FullName, @PasswordHash, @Role, @IsActive)", connection);

                command.Parameters.AddWithValue("@Username", user.Username);
                command.Parameters.AddWithValue("@FullName", user.FullName);
                command.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
                command.Parameters.AddWithValue("@Role", user.Role);
                command.Parameters.AddWithValue("@IsActive", user.IsActive);

                return command.ExecuteNonQuery() == 1;
            }
            catch (Exception ex)
            {
                throw new DataProviderException("SQL error occurred while adding the user. Please refer to exception details.", ex);
            }
        }

        internal static ValidationResult Validate(User user)
        {
            try
            {
                using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
                connection.Open();

                using SqlCommand command = new("SP_UserValidate", connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@UserId", user.Id);
                command.Parameters.AddWithValue("@Username", user.Username);

                SqlParameter flagParameter = new("@FlagNo", SqlDbType.NVarChar, 50);
                flagParameter.Direction = ParameterDirection.Output;
                command.Parameters.Add(flagParameter);

                command.ExecuteNonQuery();

                return SQLServerHelper.GetValidationResult(flagParameter, connection);
            }
            catch (Exception ex)
            {
                throw new DataProviderException("SQL error occurred while validating the user. Please refer to exception details.", ex);
            }
        }

        internal static ValidationResult ValidateLogin(string username)
        {
            try
            {
                using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
                connection.Open();

                using SqlCommand command = new("SP_LoginValidate", connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@Username", username);

                SqlParameter flagParameter = new("@FlagNo", SqlDbType.NVarChar, 50);
                flagParameter.Direction = ParameterDirection.Output;
                command.Parameters.Add(flagParameter);

                command.ExecuteNonQuery();

                return SQLServerHelper.GetValidationResult(flagParameter, connection);
            }
            catch (Exception ex)
            {
                throw new DataProviderException("SQL error occurred while validating login. Please refer to exception details.", ex);
            }
        }

        internal static bool UsernameExists(string username)
        {
            try
            {
                using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
                connection.Open();

                using SqlCommand command = new("Select Count(*) from Users where Username = @Username", connection);

                command.Parameters.AddWithValue("@Username", username);

                return Convert.ToInt32(command.ExecuteScalar()) == 1;
            }
            catch (Exception ex)
            {
                throw new DataProviderException("SQL error occurred while checking whether the username exists. Please refer to exception details.", ex);
            }
        }

        internal static bool Edit(User user, bool passwordChanged)
        {
            try
            {
                using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
                connection.Open();

                string sqlQuery = "Update Users Set " +
                    "Username = @Username, FullName = @FullName, Role = @Role, IsActive = @IsActive";

                if (passwordChanged)
                {
                    sqlQuery += ", PasswordHash = @PasswordHash";
                }

                sqlQuery += " Where Id = @Id";

                using SqlCommand command = new(sqlQuery, connection);

                command.Parameters.AddWithValue("@Username", user.Username);
                command.Parameters.AddWithValue("@FullName", user.FullName);
                command.Parameters.AddWithValue("@Role", user.Role);
                command.Parameters.AddWithValue("@IsActive", user.IsActive);
                command.Parameters.AddWithValue("@Id", user.Id);

                if (passwordChanged)
                {
                    command.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
                }

                return command.ExecuteNonQuery() == 1;
            }
            catch (Exception ex)
            {
                throw new DataProviderException("SQL error occurred while editing the user. Please refer to exception details.", ex);
            }

        }

        internal static bool UsernameExists(string username, int excludedUserId)
        {
            try
            {
                using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
                connection.Open();

                using SqlCommand command = new("Select Count(*) From Users Where Username = @Username AND Id <> @Id", connection);

                command.Parameters.AddWithValue("@Username", username);
                command.Parameters.AddWithValue("@Id", excludedUserId);

                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
            catch (Exception ex)
            {
                throw new DataProviderException("SQL error occurred while checking whether the username exists. Please refer to exception details.", ex);
            }
        }

        internal static bool Delete(int userId)
        {
            try
            {
                using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
                connection.Open();

                using SqlCommand command = new("Delete From Users Where Id = @Id", connection);
                command.Parameters.AddWithValue("@Id", userId);

                return command.ExecuteNonQuery() == 1;
            }
            catch (Exception ex)
            {
                throw new DataProviderException("SQL error occurred while deleting the user. Please refer to exception details.", ex);
            }
        }

        internal static List<User> Search(string searchText)
        {
            try
            {
                List<User> users = new List<User>();

                using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
                connection.Open();

                using SqlCommand command = new("Select Id, Username, FullName, Role, IsActive From Users " +
                    "Where Username Like @Search Or FullName Like @Search", connection);

                command.Parameters.AddWithValue("@Search", $"%{searchText}%");
                using SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    User user = new User
                    {
                        Id = (int)reader["Id"],
                        Username = (string)reader["Username"],
                        FullName = (string)reader["FullName"],
                        Role = (string)reader["Role"],
                        IsActive = (bool)reader["IsActive"]
                    };

                    users.Add(user);
                }

                return users;
            }
            catch (Exception ex)
            {
                throw new DataProviderException("SQL error occurred while searching for users. Please refer to exception details.", ex);
            }
        }

        internal static User? GetByUsername(string username)
        {
            try
            {
                using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
                connection.Open();

                using SqlCommand command = new("Select Id, Username, PasswordHash, FullName, Role, IsActive From Users " +
                    "Where Username = @Username", connection);

                command.Parameters.AddWithValue("@Username", username);

                using SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    User user = new User
                    {
                        Id = (int)reader["Id"],
                        Username = (string)reader["Username"],
                        PasswordHash = (string)reader["PasswordHash"],
                        FullName = (string)reader["FullName"],
                        Role = (string)reader["Role"],
                        IsActive = (bool)reader["IsActive"]
                    };

                    return user;
                }

                return null;
            }
            catch (Exception ex)
            {
                throw new DataProviderException("SQL error occurred while retrieving the user by username. Please refer to exception details.", ex);
            }
        }
    }
}
