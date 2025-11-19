namespace Core.Blueprints
{
	/// <summary>
	/// Data class which defines a blueprint for an entity.
	/// </summary>
	/// <remarks>
	/// Must contain only public fields to be serializable.
	/// </remarks>
	public class BlueprintDefinition
	{
		public BlueprintId id;
		public BlueprintId parentId;
		public VariantId variantId;
		public string name;
		public IComponentDefinition[] components;
	}
}
