using Core.Logging;

namespace Core.Events.Logging
{
	public static class MultiRegisterEventDisposeExtensions
	{
		/// <summary>
		/// Logs a warning before disposal if there are any remaining registrations on the event.
		/// </summary>
		/// <param name="disposableEvent">The event to be disposed.</param>
		/// <param name="eventName">The name of the event used for logging.</param>
		/// <param name="logger">The logger that will be used.</param>
		public static void DisposeVerbosely(this BaseMultiRegisterEvent disposableEvent, string eventName, ILogger logger)
		{
			if (disposableEvent.RegisterCount > 0)
			{
				logger.Warning?.LogFormat(
					"{0} still has {1} registration(s).",
					eventName,
					disposableEvent.RegisterCount);
			}

			disposableEvent.Dispose();
		}
	}
}
