using Core.Blueprints.Editor.Models;
using Core.Events;

namespace Core.Blueprints.Editor.TestPopup.Models
{
	/// <summary>
	/// Provides access to the information about an available fix that can be run for a certain <see cref="IBlueprintModel"/>.
	/// </summary>
	public interface IFixMethodModel
	{
		/// <summary>
		/// Will be called in case the fix was <see cref="Run"/> but failed.
		/// </summary>
		IEvent OnFailed { get; }

		/// <summary>
		/// Will be called in case the fix was <see cref="Run"/> and succeed.
		/// </summary>
		IEvent OnSucceed { get; }

		/// <summary>
		/// The caption about what the fix will do.
		/// </summary>
		string Caption { get; }

		/// <summary>
		/// Details about how the fix will work.
		/// </summary>
		string Details { get; }

		/// <summary>
		/// The current state of the fix.
		/// </summary>
		FixState State { get; }

		/// <summary>
		/// Runs the fix.
		/// </summary>
		void Run();
	}
}
