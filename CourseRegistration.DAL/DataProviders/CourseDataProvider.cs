using CourseRegistration.Entities;
using Framework.Common;
using Framework.Common.Exceptions;
using Framework.Common.Pagination;
using Framework.Common.Results;
using Microsoft.Data.SqlClient;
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

        internal static PagedResult<Course> GetPaged(PagedRequest request)
        {
            try
            {
                PagedResult<Course> result = new();

                string sortColumn = request.ColumnToSort switch
                {
                    "Id" => "Id",
                    "CourseCode" => "CourseCode",
                    "CourseName" => "CourseName",
                    "CreditHours" => "CreditHours",
                    "Description" => "Description",
                    "IsActive" => "IsActive",
                    _ => "Id"
                };

                string sortDirection = request.SortDescending ? "Desc" : "Asc";

                int offset = (request.PageNumber - 1) * request.PageSize;

                using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
                connection.Open();

                string orderBy = $"{sortColumn} {sortDirection}";

                if (sortColumn != "Id")
                {
                    orderBy += ", Id ASC";
                }

                using SqlCommand command = new("Select Count(*) From Courses Where CourseName Like @Search Or CourseCode Like @Search; " +
                    "Select Id, CourseCode, CourseName, CreditHours, Description, IsActive From Courses Where CourseName Like @Search Or CourseCode Like @Search " +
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
                    Course course = new Course
                    {
                        Id = (int)reader["Id"],
                        CourseCode = (string)reader["CourseCode"],
                        CourseName = (string)reader["CourseName"],
                        CreditHours = (int)reader["CreditHours"],
                        Description = reader["Description"] == DBNull.Value ? null : (string)reader["Description"],
                        IsActive = (bool)reader["IsActive"]
                    };

                    result.Items.Add(course);
                }

                return result;
            }
            catch (Exception ex)
            {
                throw new DataProviderException("SQL error occurred while retrieving paginated courses. Please refer to exception details.", ex);
            }
        }

        internal static Course? GetById(int id)
        {
            try
            {
                using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
                connection.Open();

                using SqlCommand command = new("Select Id, CourseCode, CourseName, CreditHours, Description, IsActive From Courses Where Id = @Id", connection);

                command.Parameters.AddWithValue("@Id", id);

                using SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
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

                    return course;
                }

                return null;
            }
            catch (Exception ex)
            {
                throw new DataProviderException("SQL error occurred while retrieving the course. Please refer to exception details.", ex);
            }
        }
    }
}