using System;
using System.Collections.Generic;

namespace Core.Blueprints
{
	/// <summary>
	/// A container for <see cref="IBlueprint"/>s with easy access to blueprint variants.
	/// </summary>
	public interface IBlueprintCatalog
	{
		/// <inheritdoc cref="GetBlueprint"/>
		IBlueprint this[BlueprintId blueprintId] { get; }

		/// <summary>
		/// Returns the <see cref="IBlueprint"/> with the given <see cref="BlueprintId"/>, if it exists.
		/// </summary>
		/// <exception cref="ArgumentException">Thrown when no <see cref="IBlueprint"/> can be found with the given <see cref="BlueprintId"/></exception>
		IBlueprint GetBlueprint(BlueprintId blueprintId);

		/// <summary>
		/// Returns the <see cref="IBlueprint"/> with the given <see cref="BlueprintId"/>.
		/// </summary>
		/// <returns>True, iff the <see cref="IBlueprint"/> could be found.</returns>
		bool TryGetBlueprint(BlueprintId blueprintId, out IBlueprint blueprint);

		/// <summary>
		/// Returns all existing variants of a blueprint.<br/>
		/// Works on the base of variations as well on any variation itself.
		/// </summary>
		/// <remarks>
		/// Returns an empty <see cref="IEnumerable{IBlueprint}"/>, if called for a blueprint without any variants.
		/// </remarks>
		IEnumerable<IBlueprint> GetVariants(BlueprintId blueprintId);

		/// <summary>
		/// Indicates if the blueprint has a variant for a given <see cref="VariantId"/>.
		/// </summary>
		bool HasVariant(BlueprintId blueprintId, VariantId variantId);

		/// <summary>
		/// Returns a variant of the blueprint, iff the blueprint has a variant for the given <see cref="VariantId"/>.
		/// </summary>
		/// <exception cref="ArgumentException">Thrown when the blueprint has no variation for the given <see cref="VariantId"/>.</exception>
		IBlueprint GetVariant(BlueprintId blueprintId, VariantId variantId);

		/// <summary>
		/// Provides a variant of the blueprint, if the blueprint has a variant for the given <see cref="VariantId"/>.
		/// </summary>
		/// <returns>True, iff the blueprint has a variation for the given <see cref="VariantId"/>.</returns>
		bool TryGetVariant(BlueprintId blueprintId, VariantId variantId, out IBlueprint blueprint);
	}
}
