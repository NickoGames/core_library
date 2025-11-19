using System;

namespace Core.Blueprints.Test.IntegrityTests.Tests
{
	/// <summary>
	/// Delegate method for a fix.
	/// </summary>
	/// <param name="onFixSucceed">Will be called when the fix was successful.</param>
	/// <param name="onFixFailed">Will be called when the fix was failed.</param>
	public delegate void FixDelegate(Action onFixSucceed, Action onFixFailed);
}
