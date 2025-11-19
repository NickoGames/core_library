using System.Collections.Generic;

namespace Core.Blueprints.Inheritance
{
	/// <summary>
	/// Takes care of loading all existing instances of the <see cref="InheritanceBlueprintDefinition"/> from a certain source.
	/// </summary>
	/// <remarks>
	/// There might be different implementations e.g. for an editor of the blueprints and for loading the blueprints at runtime.
	/// </remarks>
	public interface IInheritanceBlueprintLoader
	{
		/// <summary>
		/// Loads all existing blueprints.
		/// </summary>
		public IEnumerable<InheritanceBlueprintDefinition> LoadBlueprints();
	}
}
