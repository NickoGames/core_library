using Core.Events;

namespace Core.Blueprints.Editor.TestPopup.FailResultEntry.FixEntry
{
	public interface IFixEntryView
	{
		/// <summary>
		/// Will be called when the fix should be run.
		/// </summary>
		IEvent OnRun { get; }

		/// <summary>
		/// The caption to display for the fix.<br/>
		/// This caption will always be visible.
		/// </summary>
		string Caption { set; }

		/// <summary>
		/// The details to display for the fix.<br/>
		/// This is only visible if the user hovers over the details icon.
		/// </summary>
		string Details { set; }

		/// <summary>
		/// The state of the fix to display.
		/// </summary>
		FixState FixStat { set; }
	}
}
