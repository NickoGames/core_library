namespace Core.Blueprints.Editor.IntegrityTests
{
	/// <summary>
	/// The state of an <see cref="IAsyncTestSession"/>.
	/// </summary>
	public enum TestSessionState
	{
		/// <summary>
		/// No tests were run yet.
		/// </summary>
		Initial = 0,

		/// <summary>
		/// Tests are currently running.
		/// </summary>
		Running = 1,

		/// <summary>
		/// Running the tests are paused.
		/// </summary>
		Paused = 2,

		/// <summary>
		/// All current tests were run and finished.
		/// </summary>
		Finished = 3,
	}
}
