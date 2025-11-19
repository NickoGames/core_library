using System.Collections.Generic;
using Core.Logging;
using Core.Serialization;

namespace Core.Blueprints.Inheritance
{
	/// <summary>
	/// Base implementation of <see cref="IInheritanceBlueprintLoader"/> which takes care of deserializing the serialized blueprints.
	/// </summary>
	public abstract class BaseInheritanceBlueprintLoader : IInheritanceBlueprintLoader
	{
		protected ILogger Logger { get; }
		protected ISerializer Serializer { get; }

		protected BaseInheritanceBlueprintLoader(ISerializer serializer, ILogger logger)
		{
			Serializer = serializer;
			Logger = logger;
		}

		/// <inheritdoc />
		public abstract IEnumerable<InheritanceBlueprintDefinition> LoadBlueprints();

		/// <summary>
		/// Deserializes the given <see cref="InheritanceBlueprintDefinition"/>s.
		/// </summary>
		protected IEnumerable<InheritanceBlueprintDefinition> DeserializeBlueprints(IEnumerable<string> serializedBlueprints)
		{
			var result = new List<InheritanceBlueprintDefinition>();

			foreach (string serializedBlueprint in serializedBlueprints)
			{
				InheritanceBlueprintDefinition blueprint = DeserializeBlueprint(serializedBlueprint);
				result.Add(blueprint);
			}

			return result;
		}

		/// <summary>
		/// Deserializes the given <see cref="InheritanceBlueprintDefinition"/>.
		/// </summary>
		protected InheritanceBlueprintDefinition DeserializeBlueprint(string serializedBlueprint)
		{
			return Serializer.Deserialize<InheritanceBlueprintDefinition>(serializedBlueprint);
		}
	}
}
