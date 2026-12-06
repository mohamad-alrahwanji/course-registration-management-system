using Framework.Common.Results;
using System.Data.Common;

namespace Framework.Common
{
    public class SQLServerHelper
    {
        public static readonly string? DbConnectionString = null;

        static SQLServerHelper()
        {
            DbConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["DefaultDatabaseConnection"].ConnectionString;
        }

        public static ValidationResult GetValidationResult(DbParameter flagParameter, DbConnection connection)
        {
            string? flagNo = flagParameter.Value?.ToString();

            if (flagNo == FlagResult.Success)
            {
                return new ValidationResult
                {
                    IsSucceeded = true
                };
            }

            using DbCommand command = connection.CreateCommand();
            command.CommandText = "SELECT Description FROM Flag WHERE FlagNo = @FlagNo";

            DbParameter parameter = command.CreateParameter();
            parameter.ParameterName = "@FlagNo";
            parameter.Value = flagNo ?? string.Empty;
            command.Parameters.Add(parameter);

            string? message = command.ExecuteScalar()?.ToString();

            return new ValidationResult
            {
                IsSucceeded = false,
                Validations = new List<ActionResult>
                {
                    new ActionResult
                    {
                        Status = flagNo,
                        Message = message
                    }
                }
            };
        }
    }
}
