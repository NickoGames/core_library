using System;
using System.Collections.Generic;
using Core.Blueprints.Inheritance;
using Core.Blueprints.Test.IntegrityTests.Tests;

namespace Core.Blueprints.Test.IntegrityTests
{
	/// <summary>
	/// Provides fast get-only access to the context of a <see cref="BlueprintDefinitionTest"/>.<br/>
	/// </summary>
	public interface IBlueprintTestContext
	{
		/// <summary>
		/// All blueprints, including the tested one.
		/// </summary>
		IEnumerable<InheritanceBlueprintDefinition> AllBlueprints { get; }

		/// <summary>
		/// Returns true if there is a blueprint with the given <see cref="id"/>.
		/// </summary>
		bool BlueprintExists(BlueprintId id);

		/// <summary>
		/// Gets the blueprint with the given <see cref="id"/>.
		/// </summary>
		/// <exception cref="ArgumentException">In case there is no blueprint with the given id.</exception>>
		InheritanceBlueprintDefinition GetBlueprint(BlueprintId id);

		/// <summary>
		/// Tries to get the blueprint with the given <see cref="id"/>.
		/// </summary>
		bool TryGetBlueprint(BlueprintId id, out InheritanceBlueprintDefinition blueprint);

		/// <summary>
		/// Determines whether the given <see cref="blueprint"/> has any children.
		/// </summary>
		bool BlueprintHasChildren(InheritanceBlueprintDefinition blueprint);

		/// <summary>
		/// Determines whether the given <see cref="blueprint"/> has any variants.
		/// </summary>
		bool BlueprintHasVariants(InheritanceBlueprintDefinition blueprint);

		/// <summary>
		/// The amount of children the given <see cref="blueprint"/> has.
		/// </summary>
		int GetBlueprintChildCount(InheritanceBlueprintDefinition blueprint);

		/// <summary>
		/// The amount of variants the given <see cref="blueprint"/> has.
		/// </summary>
		int GetBlueprintVariantCount(InheritanceBlueprintDefinition blueprint);

		/// <summary>
		/// Gets all children of the given <see cref="blueprint"/>.
		/// </summary>
		/// <remarks>
		/// The enumerable will be empty in case the blueprint has no children.
		/// </remarks>
		IEnumerable<InheritanceBlueprintDefinition> GetBlueprintChildren(InheritanceBlueprintDefinition blueprint);

		/// <summary>
		/// Gets all variants of the given <see cref="blueprint"/>.
		/// </summary>
		/// <remarks>
		/// The enumerable will be empty in case the blueprint has no variants.
		/// </remarks>
		IEnumerable<InheritanceBlueprintDefinition> GetBlueprintVariants(InheritanceBlueprintDefinition blueprint);
	}
}
