using Core.Blueprints.Editor.TestPopup.FailResultEntry.FixEntry;
using Core.Blueprints.Editor.TestPopup.Models;

namespace Core.Blueprints.Editor.TestPopup.FailResultEntry
{
	public interface IFailResultEntryView
	{
		/// <summary>
		/// The message to display for the fail result.<br/>
		/// This will displayed in the foldout and is always visible.
		/// </summary>
		string Message { set; }

		/// <summary>
		/// The details of the fail result.
		/// </summary>
		string Details { set; }

		/// <summary>
		/// The name of the test that were run.
		/// </summary>
		string TestName { set; }

		/// <summary>
		/// The caption to display for the fix selection.
		/// </summary>
		string FixHeaderCaption { set; }

		/// <summary>
		/// Is the selection for fixes visible?
		/// </summary>
		bool FixSelectionVisible { set; }

		/// <summary>
		/// Creates a new unique <see cref="IFixEntryView"/> for the given <see cref="model"/>.
		/// </summary>
		IFixEntryView CreateFixEntryView(IFixMethodModel model);

		/// <summary>
		/// Destroys the unique <see cref="IFixEntryView"/> for the given <see cref="model"/>.
		/// </summary>
		void DestroyFixEntryView(IFixMethodModel model);
	}
}
