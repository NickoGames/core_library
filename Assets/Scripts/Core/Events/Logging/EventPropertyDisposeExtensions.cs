using Core.Logging;

namespace Core.Events.Logging
{
	public static class EventPropertyDisposeExtensions
	{
		public static void DisposeVerbosely(
			this EventProperty disposableEventProperty,
			string eventName,
			ILogger logger)
		{
			if (disposableEventProperty.RegisterCount > 0)
			{
				logger.Warning?.LogFormat(
					"{0} still has {1} registration(s).",
					eventName,
					disposableEventProperty.RegisterCount);

				//logger.Info?.Log(Environment.StackTrace);
			}

			disposableEventProperty.Dispose();
		}
	}
}
