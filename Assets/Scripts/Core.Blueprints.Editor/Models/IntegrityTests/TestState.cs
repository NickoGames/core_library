namespace Core.Blueprints.Editor.Models.IntegrityTests
{
	/// <summary>
	/// The sate of the running integrity tests on a certain blueprint.
	/// </summary>
	public enum TestState
	{
		/// <summary>
		/// No tests were running yet.
		/// </summary>
		NoTests = 0,

		/// <summary>
		/// Tests are currently running.
		/// </summary>
		TestsRunning = 1,

		/// <summary>
		/// All tests succeed.
		/// </summary>
		TestsSucceed = 2,

		/// <summary>
		/// At least one test failed.
		/// </summary>
		TestsFailed = 3
	}
}
