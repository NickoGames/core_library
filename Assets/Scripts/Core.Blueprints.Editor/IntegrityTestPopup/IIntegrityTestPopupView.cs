using Core.Blueprints.Editor.TestPopup.FailResultEntry;
using Core.Events;
using UnityEngine;

namespace Core.Blueprints.Editor.TestPopup
{
	public interface IIntegrityTestPopupView
	{
		/// <summary>
		/// Will be called when the next blueprint and its fixes should be displayed.
		/// </summary>
		IEvent OnSelectNextBlueprint { get; }

		/// <summary>
		/// Will be called when the previous blueprint and its fixes should be displayed.
		/// </summary>
		IEvent OnSelectPreviousBlueprint { get; }

		/// <summary>
		/// Will be called when any key in the editor was pressed.
		/// </summary>
		IMultiRegisterEvent<KeyCode> OnKeyPressed { get; }

		/// <summary>
		/// The name of the displayed blueprint.
		/// </summary>
		string BlueprintName { set; }

		/// <summary>
		/// The amount of failed tests.
		/// </summary>
		int FailedTestAmount { set; }

		/// <summary>
		/// The amount of available fixes.
		/// </summary>
		int AvailableFixesAmount { set; }

		/// <summary>
		/// The amount of fixes that were already run.
		/// </summary>
		int FixesRunAmount { set; }

		/// <summary>
		/// The amount of fixes that failed.
		/// </summary>
		int FailedFixesAmount { set; }

		/// <summary>
		/// Can a next blueprint be selected?
		/// </summary>
		bool CanSelectNextBlueprint { set; }

		/// <summary>
		/// Can a previous blueprint be selected?
		/// </summary>
		bool CanSelectPreviousPrevious { set; }

		/// <summary>
		/// Creates a new unique <see cref="IFailResultEntryView"/> for an entry in the list of fail results.
		/// </summary>
		IFailResultEntryView CreateTestEntryView();

		/// <summary>
		/// Destroys the given <see cref="IFailResultEntryView"/> entry in the fail result list.
		/// </summary>
		void DestroyTestEntryView(IFailResultEntryView view);
	}
}
