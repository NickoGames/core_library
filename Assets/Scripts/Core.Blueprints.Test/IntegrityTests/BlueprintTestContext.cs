using System;
using System.Collections.Generic;
using System.Linq;
using Core.Blueprints.Inheritance;

namespace Core.Blueprints.Test.IntegrityTests
{
	/// <inheritdoc />
	internal class BlueprintTestContext : IBlueprintTestContext
	{
		/// <inheritdoc />
		public IEnumerable<InheritanceBlueprintDefinition> AllBlueprints => blueprintsById.Values;

		private readonly Dictionary<BlueprintId, InheritanceBlueprintDefinition>
			blueprintsById = new();

		private readonly Dictionary<BlueprintId, List<InheritanceBlueprintDefinition>>
			childrenByParentId = new();

		private readonly Dictionary<BlueprintId, List<InheritanceBlueprintDefinition>>
			variantsByParentId = new();

		public BlueprintTestContext(IEnumerable<InheritanceBlueprintDefinition> blueprints)
		{
			foreach (InheritanceBlueprintDefinition blueprint in blueprints)
			{
				AddBlueprint(blueprint);
			}
		}

		private void AddBlueprint(InheritanceBlueprintDefinition blueprint)
		{
			if (blueprintsById.ContainsKey(blueprint.definition.id))
			{
				throw new ArgumentException("The provided blueprints have duplicated ids.");
			}

			blueprintsById.Add(blueprint.definition.id, blueprint);

			if (blueprint.definition.parentId == BlueprintId.Invalid)
			{
				return;
			}

			BlueprintId parentId = blueprint.definition.parentId;

			if (blueprint.definition.variantId == VariantId.Invalid)
			{
				if (!childrenByParentId.ContainsKey(parentId))
				{
					childrenByParentId.Add(parentId, new List<InheritanceBlueprintDefinition>());
				}

				childrenByParentId[parentId].Add(blueprint);
				return;
			}

			if (!variantsByParentId.ContainsKey(parentId))
			{
				variantsByParentId.Add(parentId, new List<InheritanceBlueprintDefinition>());
			}

			variantsByParentId[parentId].Add(blueprint);
		}

		/// <inheritdoc />
		public bool BlueprintExists(BlueprintId id)
		{
			return blueprintsById.ContainsKey(id);
		}

		/// <inheritdoc />
		public InheritanceBlueprintDefinition GetBlueprint(BlueprintId id)
		{
			return blueprintsById[id];
		}

		/// <inheritdoc />
		public bool TryGetBlueprint(BlueprintId id, out InheritanceBlueprintDefinition blueprint)
		{
			return blueprintsById.TryGetValue(id, out blueprint);
		}

		/// <inheritdoc />
		public bool BlueprintHasChildren(InheritanceBlueprintDefinition blueprint)
		{
			return childrenByParentId.ContainsKey(blueprint.definition.id);
		}

		/// <inheritdoc />
		public bool BlueprintHasVariants(InheritanceBlueprintDefinition blueprint)
		{
			return variantsByParentId.ContainsKey(blueprint.definition.id);
		}

		/// <inheritdoc />
		public int GetBlueprintChildCount(InheritanceBlueprintDefinition blueprint)
		{
			if (childrenByParentId.TryGetValue(
				    blueprint.definition.id,
				    out List<InheritanceBlueprintDefinition> children))
			{
				return children.Count;
			}

			return 0;
		}

		/// <inheritdoc />
		public int GetBlueprintVariantCount(InheritanceBlueprintDefinition blueprint)
		{
			if (variantsByParentId.TryGetValue(
				    blueprint.definition.id,
				    out List<InheritanceBlueprintDefinition> variants))
			{
				return variants.Count;
			}

			return 0;
		}

		/// <inheritdoc />
		public IEnumerable<InheritanceBlueprintDefinition> GetBlueprintChildren(
			InheritanceBlueprintDefinition blueprint)
		{
			if (childrenByParentId.TryGetValue(
				    blueprint.definition.id,
				    out List<InheritanceBlueprintDefinition> children))
			{
				return children;
			}

			return Enumerable.Empty<InheritanceBlueprintDefinition>();
		}

		/// <inheritdoc />
		public IEnumerable<InheritanceBlueprintDefinition> GetBlueprintVariants(
			InheritanceBlueprintDefinition blueprint)
		{
			if (variantsByParentId.TryGetValue(
				    blueprint.definition.id,
				    out List<InheritanceBlueprintDefinition> children))
			{
				return children;
			}

			return Enumerable.Empty<InheritanceBlueprintDefinition>();
		}
	}
}
