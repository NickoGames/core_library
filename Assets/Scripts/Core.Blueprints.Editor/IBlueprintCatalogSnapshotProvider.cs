using Core.Blueprints.Editor.Models.Editor;

namespace Core.Blueprints.Editor
{
	/// <summary>
	/// Provides <see cref="IBlueprintCatalog"/> snapshots of the sate of a <see cref="BlueprintEditorModel"/>.
	/// </summary>
	public interface IBlueprintCatalogSnapshotProvider
	{
		/// <summary>
		/// Creates a new <see cref="IBlueprintCatalog"/> based on the current state of the <see cref="BlueprintEditorModel"/>.
		/// </summary>
		/// <remarks>
		/// See the <see cref="DynamicBlueprintCatalog"/> for further information.
		/// </remarks>
		IBlueprintCatalog CreateSnapshot();
	}
}
