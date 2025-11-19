using System.Collections.Generic;
using Core.Blueprints.Editor.Serialization;
using Core.Blueprints.Inheritance;

namespace Core.Blueprints.Editor
{
	/// <inheritdoc />>
	public class BlueprintLoadingResult : IBlueprintLoadingResult
	{
		public BlueprintLoadingResult(
			IEnumerable<InheritanceBlueprintDefinition> components,
			IEnumerable<InvalidComponentInfo> invalidComponents,
			IEnumerable<MissingComponentInfo> missingComponents)
		{
			Blueprints = components;
			InvalidComponents = invalidComponents;
			MissingComponents = missingComponents;
		}

		/// <inheritdoc />>
		public IEnumerable<InheritanceBlueprintDefinition> Blueprints { get; }
		/// <inheritdoc />>
		public IEnumerable<InvalidComponentInfo> InvalidComponents { get; }
		/// <inheritdoc />>
		public IEnumerable<MissingComponentInfo> MissingComponents { get; }
	}
}
