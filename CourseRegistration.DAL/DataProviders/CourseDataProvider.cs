using CourseRegistration.Entities;
using Framework.Common;
using Framework.Common.Exceptions;
using Microsoft.Data.SqlClient;
using Framework.Common.Results;
using System.Data;

namespace CourseRegistration.DAL.DataProviders
{
    internal static class CourseDataProvider
    {
        internal static List<Course> GetAll()
        {
            try
            {
                List<Course> courses = new List<Course>();
                using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
                connection.Open();

                using SqlCommand command = new("Select Id, CourseCode, CourseName, CreditHours, Description, IsActive From Courses", connection);
                using SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Course course = new Course
                    {
                        Id = (int)reader["Id"],
                        CourseCode = (string)reader["CourseCode"],
                        CourseName = (string)reader["CourseName"],
                        CreditHours = (int)reader["CreditHours"],
                        Description = reader["Description"] == DBNull.Value ? null : (string)reader["Description"], // If it's null in DB, then assign the C# null
                        IsActive = (bool)reader["IsActive"]
                    };

                    courses.Add(course);
                }

                return courses;
            }
            catch (Exception ex)
            {
                throw new DataProviderException("SQL error occurred while retrieving courses. Please refer to exception details.", ex);
            }
        }

        internal static bool Add(Course course)
        {
            try
            {
                using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
                connection.Open();

                using SqlCommand command = new("INSERT INTO Courses (CourseCode, CourseName, CreditHours, Description, IsActive) " +
                    "VALUES (@CourseCode, @CourseName, @CreditHours, @Description, @IsActive)", connection);

                command.Parameters.AddWithValue("@CourseCode", course.CourseCode);
                command.Parameters.AddWithValue("@CourseName", course.CourseName);
                command.Parameters.AddWithValue("@CreditHours", course.CreditHours);
                command.Parameters.AddWithValue("@Description", (object?)course.Description ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsActive", course.IsActive);

                int affectedRows = command.ExecuteNonQuery();

                return affectedRows == 1;
            }
            catch (Exception ex)
            {
                throw new DataProviderException("SQL error occurred while adding the course. Please refer to exception details.", ex);
            }
        }

        internal static ValidationResult Validate(Course course)
        {
            try
            {
                using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
                connection.Open();

                using SqlCommand command = new("SP_CourseValidate", connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@CourseId", course.Id);
                command.Parameters.AddWithValue("@CourseCode", course.CourseCode);
                command.Parameters.AddWithValue("@CourseName", course.CourseName);

                SqlParameter flagParameter = new("@FlagNo", SqlDbType.NVarChar, 50);
                flagParameter.Direction = ParameterDirection.Output;
                command.Parameters.Add(flagParameter);

                command.ExecuteNonQuery();

                return SQLServerHelper.GetValidationResult(flagParameter, connection);
            }
            catch (Exception ex)
            {
                throw new DataProviderException("SQL error occurred while validating the course. Please refer to exception details.", ex);
            }
        }

        internal static bool CourseCodeExists(string courseCode)
        {
            try
            {
                using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
                connection.Open();

                using SqlCommand command = new("Select Count(*) from Courses Where CourseCode = @CourseCode", connection);
                command.Parameters.AddWithValue("@CourseCode", courseCode);

                return Convert.ToInt32(command.ExecuteScalar()) != 0;
            }
            catch (Exception ex)
            {
                throw new DataProviderException("SQL error occurred while checking whether the course code exists. Please refer to exception details.", ex);
            }
        }

        internal static bool CourseNameExists(string courseName)
        {
            try
            {
                using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
                connection.Open();

                using SqlCommand command = new("Select Count(*) from Courses Where CourseName = @CourseName", connection);
                command.Parameters.AddWithValue("@CourseName", courseName);

                return Convert.ToInt32(command.ExecuteScalar()) != 0;
            }
            catch (Exception ex)
            {
                throw new DataProviderException("SQL error occurred while checking whether the course name exists. Please refer to exception details.", ex);
            }
        }

        internal static bool Delete(int courseId)
        {
            try
            {
                using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
                connection.Open();

                using SqlCommand command = new("Delete From Courses Where Id = @Id", connection);
                command.Parameters.AddWithValue("@Id", courseId);

                return command.ExecuteNonQuery() == 1;
            }
            catch (Exception ex)
            {
                throw new DataProviderException("SQL error occurred while deleting the course. Please refer to exception details.", ex);
            }
        }

        internal static bool Edit(Course course)
        {
            try
            {
                using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
                connection.Open();

                using SqlCommand command = new("Update Courses Set" +
                    " CourseCode = @CourseCode, CourseName = @CourseName, CreditHours = @CreditHours, Description = @Description, IsActive = @IsActive" +
                    " Where Id = @Id", connection);

                command.Parameters.AddWithValue("@CourseCode", course.CourseCode);
                command.Parameters.AddWithValue("@CourseName", course.CourseName);
                command.Parameters.AddWithValue("@CreditHours", course.CreditHours);
                command.Parameters.AddWithValue("@Description", (object?)course.Description ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsActive", course.IsActive);
                command.Parameters.AddWithValue("@Id", course.Id);

                return command.ExecuteNonQuery() == 1;
            }
            catch (Exception ex)
            {
                throw new DataProviderException("SQL error occurred while editing the course. Please refer to exception details.", ex);
            }
        }

        internal static bool CourseCodeExists(string courseCode, int excludedCourseId)
        {
            try
            {
                using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
                connection.Open();

                using SqlCommand command = new("Select Count(*) from Courses Where CourseCode = @CourseCode And Id <> @Id", connection);
                command.Parameters.AddWithValue("@CourseCode", courseCode);
                command.Parameters.AddWithValue("@Id", excludedCourseId);

                return Convert.ToInt32(command.ExecuteScalar()) != 0;
            }
            catch (Exception ex)
            {
                throw new DataProviderException("SQL error occurred while checking whether the course code exists. Please refer to exception details.", ex);
            }
        }

        internal static bool CourseNameExists(string courseName, int excludedCourseId)
        {
            try
            {
                using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
                connection.Open();

                using SqlCommand command = new("Select Count(*) from Courses Where CourseName = @CourseName And Id <> @Id", connection);
                command.Parameters.AddWithValue("@CourseName", courseName);
                command.Parameters.AddWithValue("@Id", excludedCourseId);

                return Convert.ToInt32(command.ExecuteScalar()) != 0;
            }
            catch (Exception ex)
            {
                throw new DataProviderException("SQL error occurred while checking whether the course name exists. Please refer to exception details.", ex);
            }
        }

        internal static List<Course> Search(string searchText)
        {
            try
            {
                List<Course> courses = new List<Course>();

                using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
                connection.Open();

                using SqlCommand command = new("Select Id, CourseCode, CourseName, CreditHours, Description, IsActive From Courses" +
                    " Where CourseName Like @Search Or CourseCode Like @Search", connection);

                command.Parameters.AddWithValue("@Search", $"%{searchText}%");

                using SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Course course = new Course
                    {
                        Id = (int)reader["Id"],
                        CourseCode = (string)reader["CourseCode"],
                        CourseName = (string)reader["CourseName"],
                        CreditHours = (int)reader["CreditHours"],
                        Description = reader["Description"] == DBNull.Value ? null : (string)reader["Description"],
                        IsActive = (bool)reader["IsActive"]
                    };

                    courses.Add(course);
                }

                return courses;
            }
            catch (Exception ex)
            {
                throw new DataProviderException("SQL error occurred while searching for courses. Please refer to exception details.", ex);
            }
        }
    }
}