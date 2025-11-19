namespace Core.Blueprints.Editor.TestPopup
{
	/// <summary>
	/// The state of fix of fail result.
	/// </summary>
	public enum FixState
	{
		/// <summary>
		/// The fix was not run yet.
		/// </summary>
		NotRun = 0,

		/// <summary>
		/// The fix succeed.
		/// </summary>
		Succeed = 1,

		/// <summary>
		/// The fix failed.
		/// </summary>
		Failed = 2,
	}
}
