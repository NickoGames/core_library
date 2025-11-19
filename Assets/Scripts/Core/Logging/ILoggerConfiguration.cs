namespace Core.Logging
{
    public interface ILoggerConfiguration
    {
        bool IsDebugEnabled { get; }

        bool IsInfoEnabled { get; }

        bool IsWarningEnabled { get; }

        bool IsErrorEnabled { get; }
    }
}
