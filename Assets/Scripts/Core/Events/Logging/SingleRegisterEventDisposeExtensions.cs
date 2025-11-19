using Core.Logging;

namespace Core.Events.Logging
{
	public static class SingleRegisterEventDisposeExtensions
	{
		/// <summary>
		/// Logs a warning before disposal if there is a remaining registrations on the event.
		/// </summary>
		/// <param name="disposableEvent">The event to be disposed.</param>
		/// <param name="eventName">The name of the event used for logging.</param>
		/// <param name="logger">The logger that will be used.</param>
		public static void DisposeVerbosely(this BaseSingleRegisterEvent disposableEvent, string eventName, ILogger logger)
		{
			if (disposableEvent.HasRegistration)
			{
				logger.Warning?.LogFormat($"{eventName} still has a registration.");
			}

			disposableEvent.Dispose();
		}
	}
}
