using System.Collections.Generic;
using Core.Blueprints.Editor.Serialization;
using Core.Blueprints.Inheritance;

namespace Core.Blueprints.Editor
{
	/// <summary>
	/// The <see cref="IInheritanceBlueprintLoader"/> used for the <see cref="BlueprintEditorWindow{TModel,TWindow}"/>. <br/>
	/// This loader provides additional methods to save and delete <see cref="InheritanceBlueprintDefinition"/>s.
	/// </summary>
	public interface IEditorInheritanceBlueprintLoader : IInheritanceBlueprintLoader
	{
		/// <inheritdoc cref="IInheritanceBlueprintLoader.LoadBlueprints"/>>
		IBlueprintLoadingResult LoadBlueprintsAdvanced();

		/// <summary>
		/// Loads all existing <see cref="InheritanceBlueprintDefinition"/> with the given resolve infos.<br/>
		/// The changed done during the resolving will automatically be saved.
		/// </summary>
		IBlueprintLoadingResult ResolveBlueprints(
			IEnumerable<ComponentResolvingInfo> componentResolvingInfos,
			IEnumerable<FieldResolvingInfo> fieldResolvingInfos);

		/// <summary>
		/// Saves the given blueprint to a file.
		/// </summary>
		void SaveBlueprint(InheritanceBlueprintDefinition blueprint);

		/// <summary>
		/// Saves the given blueprints to files.
		/// </summary>
		void SaveBlueprints(IEnumerable<InheritanceBlueprintDefinition> blueprints);

		/// <summary>
		/// Deletes the given blueprint.
		/// </summary>
		void DeleteBlueprint(InheritanceBlueprintDefinition blueprint);
	}
}
