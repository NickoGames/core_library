using System;

namespace Core.Logging
{
    public interface ILogChannel
    {
        void Log(string message);

        void LogFormat(string format, params object[] args);

        void LogException(Exception exception);
    }
}