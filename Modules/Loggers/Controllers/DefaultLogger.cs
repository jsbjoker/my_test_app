using System;
using UnityEngine;

namespace Modules.Loggers
{
    public class DefaultLogger : ILogger
    {
        private readonly UnityEngine.ILogger _logger = Debug.unityLogger;

        public void Log(string tag, string message)
        {
            _logger.Log(tag, message);
        }

        public void LogWarning(string tag, string message)
        {
            _logger.LogWarning(tag, message);
        }

        public void LogError(string tag, string message)
        {
            _logger.LogError(tag, message);
        }

        public void LogException(Exception ex)
        {
            _logger.LogException(ex);
        }
    }
}