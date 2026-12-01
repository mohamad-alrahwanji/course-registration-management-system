using Serilog;
using Serilog.Core;

namespace Framework.Common
{
    public enum LoggingTypes
    {
        Exception = 1,
        Information = 2
    }
    public static  class LoggingHelper
    {
       private static readonly ILogger _logger = new LoggerConfiguration().WriteTo.File(
           Path.Combine(AppContext.BaseDirectory, "Logs", "log-.txt"),
           rollingInterval: RollingInterval.Day
           ).CreateLogger();

        public static void LogError(LoggingTypes type, string message, Exception? exception = null, object? details = null)
        {
            if (type == LoggingTypes.Exception)
            {
                _logger.Error(exception, "{Message} | Details: {@Details}", message, details);
            }
            else
            {
                _logger.Information("{Message} | Details: {@Details}", message, details);
            }
        }
    }
}

