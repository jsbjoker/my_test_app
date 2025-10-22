using System;

namespace Modules.Loggers
{
    public interface ILogger
    {
        void Log(string tag, string message);
        void LogWarning(string tag, string message);
        void LogError(string tag, string message);
        void LogException(Exception ex);
    }
}