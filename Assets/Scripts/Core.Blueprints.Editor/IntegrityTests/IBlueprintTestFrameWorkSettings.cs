using System;

namespace Core.Blueprints.Editor.IntegrityTests
{
	/// <summary>
	/// Settings for the <see cref="BlueprintTestFramework"/>.
	/// </summary>
	public interface IBlueprintTestFrameWorkSettings
	{
		/// <summary>
		/// The duration of how long the integrity tests will run per frame.
		/// </summary>
		TimeSpan IntegrityTestDuration { get; }
	}
}
