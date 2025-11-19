using System.Collections.Generic;
using Core.Blueprints.Editor.Serialization;
using Core.Blueprints.Inheritance;

namespace Core.Blueprints.Editor
{
	/// <summary>
	/// Contains information about a collection of loaded <see cref="InheritanceBlueprintDefinition"/> by the <see cref="IEditorInheritanceBlueprintLoader"/> <br/>
	/// As well as information about blueprints that could not be loaded.
	/// </summary>
	public interface IBlueprintLoadingResult
	{
		IEnumerable<InheritanceBlueprintDefinition> Blueprints { get; }

		IEnumerable<InvalidComponentInfo> InvalidComponents { get; }

		IEnumerable<MissingComponentInfo> MissingComponents { get; }
	}
}
