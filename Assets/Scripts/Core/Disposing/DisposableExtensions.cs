using System;
using Core.Logging;

namespace Core.Disposing
{
	public static class DisposableExtensions
	{
		/// <summary>
		/// Disposes a <see cref="IDisposable"/> and logs any occurring <see cref="Exception"/> into the given <see cref="logger"/>'s <see cref="ILogger.Exception"/> channel.
		/// </summary>
		/// <remarks>
		/// Does not rethrow any exception.
		/// </remarks>
		/// <exception cref="NullReferenceException">If the given <see cref="disposable"/> is <c>null</c>.</exception>
		public static void Dispose<TDisposable>(this TDisposable disposable, ILogger logger)
			where TDisposable : IDisposable
		{
			disposable.Dispose(logger?.Exception);
		}

		/// <summary>
		/// Disposes a <see cref="IDisposable"/> and logs any occurring <see cref="Exception"/> into the given <see cref="ILogChannel"/>.
		/// </summary>
		/// <remarks>
		/// Does not rethrow any exception.
		/// </remarks>
		/// <exception cref="NullReferenceException">If the given <see cref="disposable"/> is <c>null</c>.</exception>
		public static void Dispose<TDisposable>(this TDisposable disposable, ILogChannel logChannel)
			where TDisposable : IDisposable
		{
			try
			{
				disposable.Dispose();
			}
			catch (Exception e)
			{
				logChannel?.LogException(e);
			}
		}
	}
}
