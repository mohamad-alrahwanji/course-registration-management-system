using CourseRegistration.Entities;
using Framework.Common;
using Framework.Common.Exceptions;
using Microsoft.Data.SqlClient;
using Framework.Common.Results;
using System.Data;

namespace CourseRegistration.DAL.DataProviders;

internal static class ClassDataProvider
{
    internal static List<Class> GetAll()
    {
        try
        {
            List<Class> classes = new List<Class>();

            using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
            connection.Open();

            using SqlCommand command = new("Select Classes.Id, Classes.ClassName, Classes.Instructor, Classes.Capacity, Classes.StartDate, " +
                "Classes.EndDate, Classes.Schedule, Classes.IsActive, Classes.CourseId, Courses.CourseName, Courses.CourseCode, " +
                "(Select Count(*) From Registrations Where Registrations.ClassId = Classes.Id And Registrations.Status = 'Active') As RegisteredCount " +
                "From Classes Inner Join Courses On Classes.CourseId = Courses.Id", connection);

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                Class courseClass = new Class
                {
                    Id = (int)reader["Id"],
                    CourseCode = (string)reader["CourseCode"],
                    CourseId = (int)reader["CourseId"],
                    ClassName = (string)reader["ClassName"],
                    CourseName = (string)reader["CourseName"],
                    Instructor = (string)reader["Instructor"],
                    Capacity = (int)reader["Capacity"],
                    RegisteredCount = (int)reader["RegisteredCount"],
                    StartDate = (DateTime)reader["StartDate"],
                    EndDate = (DateTime)reader["EndDate"],
                    Schedule = (string)reader["Schedule"],
                    IsActive = (bool)reader["IsActive"]
                };
                classes.Add(courseClass);
            }
            return classes;
        }
        catch (Exception ex)
        {
            throw new DataProviderException("SQL error occurred while retrieving classes. Please refer to exception details.", ex);
        }
    }

    internal static bool Add(Class courseClass)
    {
        try
        {
            using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
            connection.Open();

            using SqlCommand command = new("Insert Into Classes (CourseId, ClassName, Instructor, Capacity, StartDate, EndDate, Schedule, IsActive) " +
                "Values (@CourseId, @ClassName, @Instructor, @Capacity, @StartDate, @EndDate, @Schedule, @IsActive)", connection);

            command.Parameters.AddWithValue("@CourseId", courseClass.CourseId);
            command.Parameters.AddWithValue("@ClassName", courseClass.ClassName);
            command.Parameters.AddWithValue("@Instructor", courseClass.Instructor);
            command.Parameters.AddWithValue("@Capacity", courseClass.Capacity);
            command.Parameters.AddWithValue("@StartDate", courseClass.StartDate);
            command.Parameters.AddWithValue("@EndDate", courseClass.EndDate);
            command.Parameters.AddWithValue("@Schedule", courseClass.Schedule);
            command.Parameters.AddWithValue("@IsActive", courseClass.IsActive);

            return command.ExecuteNonQuery() == 1;
        }
        catch (Exception ex)
        {
            throw new DataProviderException("SQL error occurred while adding the class. Please refer to exception details.", ex);
        }
    }

    internal static ValidationResult Validate(Class courseClass)
    {
        try
        {
            using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
            connection.Open();

            using SqlCommand command = new("SP_ClassValidate", connection);
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@ClassId", courseClass.Id);
            command.Parameters.AddWithValue("@Instructor", courseClass.Instructor);
            command.Parameters.AddWithValue("@StartDate", courseClass.StartDate);
            command.Parameters.AddWithValue("@EndDate", courseClass.EndDate);
            command.Parameters.AddWithValue("@Schedule", courseClass.Schedule);
            command.Parameters.AddWithValue("@IsActive", courseClass.IsActive);

            SqlParameter flagParameter = new("@FlagNo", SqlDbType.NVarChar, 50);
            flagParameter.Direction = ParameterDirection.Output;
            command.Parameters.Add(flagParameter);

            command.ExecuteNonQuery();

            return SQLServerHelper.GetValidationResult(flagParameter, connection);
        }
        catch (Exception ex)
        {
            throw new DataProviderException("SQL error occurred while validating the class. Please refer to exception details.", ex);
        }
    }

    internal static bool Delete(int classId)
    {
        try
        {
            using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
            connection.Open();

            using SqlCommand command = new("Delete from Classes where Id = @Id", connection);

            command.Parameters.AddWithValue("@Id", classId);

            return command.ExecuteNonQuery() == 1;
        }
        catch (Exception ex)
        {
            throw new DataProviderException("SQL error occurred while deleting the class. Please refer to exception details.", ex);
        }
    }

    internal static bool Edit(Class courseClass)
    {
        try
        {
            using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
            connection.Open();

            using SqlCommand command = new("Update Classes Set CourseId = @CourseId, ClassName = @ClassName, Instructor = @Instructor, " +
                "Capacity = @Capacity, StartDate = @StartDate, EndDate = @EndDate, Schedule = @Schedule, IsActive = @IsActive Where Id = @Id",
                connection);

            command.Parameters.AddWithValue("@CourseId", courseClass.CourseId);
            command.Parameters.AddWithValue("@ClassName", courseClass.ClassName);
            command.Parameters.AddWithValue("@Instructor", courseClass.Instructor);
            command.Parameters.AddWithValue("@Capacity", courseClass.Capacity);
            command.Parameters.AddWithValue("@StartDate", courseClass.StartDate);
            command.Parameters.AddWithValue("@EndDate", courseClass.EndDate);
            command.Parameters.AddWithValue("@Schedule", courseClass.Schedule);
            command.Parameters.AddWithValue("@IsActive", courseClass.IsActive);
            command.Parameters.AddWithValue("@Id", courseClass.Id);

            return command.ExecuteNonQuery() == 1;
        }
        catch (Exception ex)
        {
            throw new DataProviderException("SQL error occurred while editing the class. Please refer to exception details.", ex);
        }
    }

    internal static List<Class> Search(string searchText)
    {
        try
        {
            List<Class> classes = new List<Class>();
            using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
            connection.Open();

            using SqlCommand command = new("Select Classes.Id, Classes.ClassName, Classes.Instructor, Classes.Capacity, Classes.StartDate, " +
                "Classes.EndDate, Classes.Schedule, Classes.IsActive, Classes.CourseId, Courses.CourseName, Courses.CourseCode, " +
                "(Select Count(*) From Registrations Where Registrations.ClassId = Classes.Id And Registrations.Status = 'Active') As RegisteredCount " +
                "From Classes Inner Join Courses On Classes.CourseId = Courses.Id " +
                "Where Classes.ClassName Like @Search Or Courses.CourseName Like @Search", connection);

            command.Parameters.AddWithValue("@Search", $"%{searchText}%");

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                Class courseClass = new Class
                {
                    Id = (int)reader["Id"],
                    CourseCode = (string)reader["CourseCode"],
                    CourseId = (int)reader["CourseId"],
                    ClassName = (string)reader["ClassName"],
                    CourseName = (string)reader["CourseName"],
                    Instructor = (string)reader["Instructor"],
                    Capacity = (int)reader["Capacity"],
                    RegisteredCount = (int)reader["RegisteredCount"],
                    StartDate = (DateTime)reader["StartDate"],
                    EndDate = (DateTime)reader["EndDate"],
                    Schedule = (string)reader["Schedule"],
                    IsActive = (bool)reader["IsActive"]
                };
                classes.Add(courseClass);
            }
            return classes;
        }
        catch (Exception ex)
        {
            throw new DataProviderException("SQL error occurred while searching for classes. Please refer to exception details.", ex);
        }
    }

    internal static List<Class> GetActive()
    {
        try
        {
            List<Class> classes = new List<Class>();

            using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
            connection.Open();

            using SqlCommand command = new("Select Classes.Id, Classes.CourseId, Classes.ClassName, Classes.Instructor, Classes.Capacity, " +
                "Classes.StartDate, Classes.EndDate, Classes.Schedule, Classes.IsActive, Courses.CourseName, Courses.CourseCode, " +
                "(Select Count(*) From Registrations Where Registrations.ClassId = Classes.Id And Registrations.Status = 'Active') As RegisteredCount " +
                "From Classes Inner Join Courses On Classes.CourseId = Courses.Id Where Classes.IsActive = 1", connection);

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                Class courseClass = new Class
                {
                    Id = (int)reader["Id"],
                    CourseId = (int)reader["CourseId"],
                    CourseCode = (string)reader["CourseCode"],
                    CourseName = (string)reader["CourseName"],
                    ClassName = (string)reader["ClassName"],
                    Instructor = (string)reader["Instructor"],
                    Capacity = (int)reader["Capacity"],
                    RegisteredCount = (int)reader["RegisteredCount"],
                    StartDate = (DateTime)reader["StartDate"],
                    EndDate = (DateTime)reader["EndDate"],
                    Schedule = (string)reader["Schedule"],
                    IsActive = (bool)reader["IsActive"]
                };

                classes.Add(courseClass);
            }

            return classes;
        }
        catch (Exception ex)
        {
            throw new DataProviderException("SQL error occurred while retrieving active classes. Please refer to exception details.", ex);
        }
    }

    internal static bool IsAvailable(int classId)
    {
        try
        {
            using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
            connection.Open();

            using SqlCommand command = new("Select Count(*) From Classes Where Id = @Id And IsActive = 1 And (Select Count(*) From " +
                "Registrations Where Registrations.ClassId = Classes.Id And Registrations.Status = 'Active') < Capacity", connection);

            command.Parameters.AddWithValue("@Id", classId);

            return Convert.ToInt32(command.ExecuteScalar()) != 0;
        }
        catch (Exception ex)
        {
            throw new DataProviderException("SQL error occurred while checking class availability. Please refer to exception details.", ex);
        }
    }

    internal static List<Class> SearchActive(string searchText)
    {
        try
        {
            List<Class> classes = new List<Class>();

            using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
            connection.Open();

            using SqlCommand command = new("Select Classes.Id, Classes.CourseId, Classes.ClassName, Classes.Instructor, Classes.Capacity, " +
                "Classes.StartDate, Classes.EndDate, Classes.Schedule, Classes.IsActive, Courses.CourseName, Courses.CourseCode, " +
                "(Select Count(*) From Registrations Where Registrations.ClassId = Classes.Id And Registrations.Status = 'Active') As RegisteredCount " +
                "From Classes Inner Join Courses On Classes.CourseId = Courses.Id Where Classes.IsActive = 1 And " +
                "(Courses.CourseName Like @Search Or Courses.CourseCode Like @Search)", connection);

            command.Parameters.AddWithValue("@Search", $"%{searchText}%");

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                Class courseClass = new Class
                {
                    Id = (int)reader["Id"],
                    CourseId = (int)reader["CourseId"],
                    CourseCode = (string)reader["CourseCode"],
                    CourseName = (string)reader["CourseName"],
                    ClassName = (string)reader["ClassName"],
                    Instructor = (string)reader["Instructor"],
                    Capacity = (int)reader["Capacity"],
                    RegisteredCount = (int)reader["RegisteredCount"],
                    StartDate = (DateTime)reader["StartDate"],
                    EndDate = (DateTime)reader["EndDate"],
                    Schedule = (string)reader["Schedule"],
                    IsActive = (bool)reader["IsActive"]
                };

                classes.Add(courseClass);
            }

            return classes;
        }
        catch (Exception ex)
        {
            throw new DataProviderException("SQL error occurred while searching for active classes. Please refer to exception details.", ex);
        }
    }

    internal static List<Class> GetByCourseId(int courseId)
    {
        try
        {
            List<Class> classes = new List<Class>();

            using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
            connection.Open();

            using SqlCommand command = new("Select Classes.Id, Classes.ClassName, Classes.Instructor, Classes.Capacity, Classes.StartDate, " +
                "Classes.EndDate, Classes.Schedule, Classes.IsActive, Classes.CourseId, Courses.CourseName, Courses.CourseCode, " +
                "(Select Count(*) From Registrations Where Registrations.ClassId = Classes.Id And Registrations.Status = 'Active') As RegisteredCount " +
                "From Classes Inner Join Courses On Classes.CourseId = Courses.Id Where Classes.CourseId = @CourseId", connection);

            command.Parameters.AddWithValue("@CourseId", courseId);

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                Class courseClass = new Class
                {
                    Id = (int)reader["Id"],
                    CourseId = (int)reader["CourseId"],
                    CourseCode = (string)reader["CourseCode"],
                    ClassName = (string)reader["ClassName"],
                    CourseName = (string)reader["CourseName"],
                    Instructor = (string)reader["Instructor"],
                    Capacity = (int)reader["Capacity"],
                    RegisteredCount = (int)reader["RegisteredCount"],
                    StartDate = (DateTime)reader["StartDate"],
                    EndDate = (DateTime)reader["EndDate"],
                    Schedule = (string)reader["Schedule"],
                    IsActive = (bool)reader["IsActive"]
                };
                classes.Add(courseClass);
            }
            return classes;
        }
        catch (Exception ex)
        {
            throw new DataProviderException("SQL error occurred while retrieving classes by course ID. Please refer to exception details.", ex);
        }
    }

    internal static string GetSchedule(int classId)
    {
        try
        {
            using SqlConnection connection = new(SQLServerHelper.DbConnectionString);
            connection.Open();

            using SqlCommand command = new("Select Schedule From Classes Where Id = @ClassId", connection);

            command.Parameters.AddWithValue("@ClassId", classId);

            return (string)command.ExecuteScalar();
        }
        catch (Exception ex)
        {
            throw new DataProviderException("SQL error occurred while retrieving the class schedule. Please refer to exception details.", ex);
        }
    }
}