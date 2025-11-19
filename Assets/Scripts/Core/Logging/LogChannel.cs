using System;

namespace Core.Logging
{
    public class LogChannel : ILogChannel
    {
	    private readonly Action<string> logAction;
	    private readonly Action<Exception> logExceptionAction;
	    private readonly Action<string, object[]> logFormatAction;

	    public LogChannel(
		    Action<string> logAction,
		    Action<string, object[]> logFormatAction,
		    Action<Exception> logExceptionAction)
	    {
		    this.logAction = logAction;
		    this.logFormatAction = logFormatAction;
		    this.logExceptionAction = logExceptionAction;
	    }

	    public void Log(string message)
	    {
		    logAction(message);
	    }

	    public void LogFormat(string format, params object[] args)
	    {
		    logFormatAction(format, args);
	    }

	    public void LogException(Exception exception)
	    {
		    logExceptionAction(exception);
	    }
    }
}
