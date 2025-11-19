using Core.Events;

namespace Core.Blueprints.Editor.TestPopup.Models
{
	public interface IIntegrityTestPopupModel
	{
		/// <summary>
		/// Will be called when the <see cref="SelectedBlueprint"/> changed.
		/// </summary>
		IEvent<IBlueprintResultModel, IBlueprintResultModel> OnSelectedBlueprintChanged { get; }

		/// <summary>
		/// The currently selected <see cref="IBlueprintResultModel"/>.
		/// </summary>
		IBlueprintResultModel SelectedBlueprint { get; }

		/// <summary>
		/// True if the <see cref="SelectedBlueprint"/> is the first available.
		/// </summary> 
		bool SelectedBlueprintIsFirst { get; }

		/// <summary>
		/// True if the <see cref="SelectedBlueprint"/> is the last available.
		/// </summary> 
		bool SelectedBlueprintIsLast { get; }

		/// <summary>
		/// True in case any fixes were run.
		/// </summary>
		bool FixesWereRun { get; }

		/// <summary>
		/// Will select the next <see cref="IBlueprintResultModel"/> if there is any.
		/// </summary> 
		void SelectNextBlueprint();

		/// <summary>
		/// Will select the previous <see cref="IBlueprintResultModel"/> if there is any.
		/// </summary> 
		void SelectPreviousBlueprint();
	}
}
