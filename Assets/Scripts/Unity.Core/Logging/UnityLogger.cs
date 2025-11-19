using Core.Logging;

namespace Unity.Core.Logging
{
	public class UnityLogger : ILogger
	{
		public ILogChannel Debug
		{
			get { return configuration == null || configuration.IsDebugEnabled ? debug : null; }
		}
		private readonly ILogChannel debug = new LogChannel(
			UnityEngine.Debug.Log,
			UnityEngine.Debug.LogFormat,
			UnityEngine.Debug.LogException);

		public ILogChannel Info
		{
			get { return configuration == null || configuration.IsInfoEnabled ? info : null; }
		}
		private readonly ILogChannel info = new LogChannel(
			UnityEngine.Debug.Log,
			UnityEngine.Debug.LogFormat,
			UnityEngine.Debug.LogException);

		public ILogChannel Warning
		{
			get { return configuration == null || configuration.IsWarningEnabled ? warning : null; }
		}
		private readonly ILogChannel warning = new LogChannel(
			UnityEngine.Debug.LogWarning,
			UnityEngine.Debug.LogWarningFormat,
			UnityEngine.Debug.LogException);

		public ILogChannel Error
		{
			get { return configuration == null || configuration.IsErrorEnabled ? error : null; }
		}
		private readonly ILogChannel error = new LogChannel(
			UnityEngine.Debug.LogError,
			UnityEngine.Debug.LogErrorFormat,
			UnityEngine.Debug.LogException);
		
		public ILogChannel Exception
		{
			get { return configuration == null || configuration.IsErrorEnabled ? exception : null; }
		}
		private readonly ILogChannel exception = new LogChannel(
			UnityEngine.Debug.LogError,
			UnityEngine.Debug.LogErrorFormat,
			UnityEngine.Debug.LogException);

		private readonly ILoggerConfiguration configuration;

		public UnityLogger(ILoggerConfiguration configuration = null)
		{
			this.configuration = configuration;
		}
	}
}
