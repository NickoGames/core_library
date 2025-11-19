using System;
using System.Collections.Generic;

namespace Core.Blueprints
{
	/// <summary>
	/// Contains the definition of an <see cref="Entity"/> in an <see cref="BlueprintBasedEcs{TTime,TSystem}"/>.
	/// </summary>
	public interface IBlueprint
	{
		/// <summary>
		/// The name of the blueprint.
		/// </summary>
		string Name { get; }

		/// <summary>
		/// The unique id of the blueprint.
		/// </summary>
		BlueprintId Id { get; }

		/// <summary>
		/// Only set if this blueprint is a variation of another blueprint. <see cref="Core.ECS.Blueprints.VariantId.Invalid"/> otherwise.
		/// </summary>
		VariantId VariantId { get; }

		/// <summary>
		/// Only set if this blueprint is inherited from another blueprint.
		/// </summary>
		IBlueprint Parent { get; }

		/// <summary>
		/// All components of this blueprint.
		/// </summary>
		IEnumerable<IComponentDefinition> Components { get; }

		/// <inheritdoc cref="IBlueprintCatalog.GetVariants"/>
		IEnumerable<IBlueprint> Variants { get; }

		/// <summary>
		/// Indicates if this blueprint has component of the given type.
		/// </summary>
		bool HasComponent<TComponent>() where TComponent : class, IComponentDefinition;

		/// <summary>
		/// Returns this blueprint's component of the given type.
		/// </summary>
		/// <exception cref="InvalidOperationException">Thrown when this blueprint does not have the requested component.</exception>
		TComponent GetComponent<TComponent>() where TComponent : class, IComponentDefinition;

		/// <inheritdoc cref="GetComponent{TComponent}"/>
		IComponentDefinition GetComponent(Type componentType);

		/// <summary>
		/// Provides this blueprint's component of the given type.
		/// </summary>
		/// <returns>True, iff this blueprint has the requested component.</returns>
		bool TryGetComponent<TComponent>(out TComponent component) where TComponent : class, IComponentDefinition;

		/// <inheritdoc cref="TryGetComponent{TComponent}"/>
		bool TryGetComponent(Type componentType, out IComponentDefinition component);

		/// <inheritdoc cref="IBlueprintCatalog.HasVariant"/>
		bool HasVariant(VariantId variantId);

		/// <inheritdoc cref="IBlueprintCatalog.GetVariant"/>
		IBlueprint GetVariant(VariantId variantId);

		/// <inheritdoc cref="IBlueprintCatalog.TryGetVariant"/>
		bool TryGetVariant(VariantId variantId, out IBlueprint blueprint);
	}
}
