using System;
using System.Collections.Generic;

namespace Core.Blueprints
{
	/// <inheritdoc cref="IBlueprintCatalog"/>
	public class BlueprintCatalog : IBlueprintCatalog
	{
		public IBlueprint this[BlueprintId blueprintId]
		{
			get
			{
				if (!TryGetBlueprint(blueprintId, out IBlueprint blueprint))
				{
					throw new ArgumentException(
						$"Cannot get {nameof(IBlueprint)} for {blueprintId}.",
						nameof(blueprintId));
				}
				return blueprint;
			}
		}

		private readonly Dictionary<BlueprintId, IBlueprint> blueprintsById;

		private readonly Dictionary<BlueprintId, Dictionary<VariantId, IBlueprint>> variantsByParentBlueprintId;

		/// <summary>
		/// Creates a new instance and creates a <see cref="IBlueprint"/> entry for each given <see cref="BlueprintDefinition"/>.
		/// </summary>
		/// <exception cref="ArgumentException">If a given <see cref="BlueprintDefinition"/> has an invalid <see cref="BlueprintId"/>.</exception>
		/// <exception cref="ArgumentException">If two <see cref="BlueprintDefinition"/>s share the same <see cref="BlueprintId"/>.</exception>
		/// <exception cref="ArgumentException">If a <see cref="BlueprintDefinition"/> with a valid <see cref="VariantId"/> has no valid parent.</exception>
		public BlueprintCatalog(IEnumerable<BlueprintDefinition> blueprintDefinitions)
		{
			// setup blueprint lookup
			blueprintsById = CreateBlueprintLookup(blueprintDefinitions);

			// setup variant lookup
			variantsByParentBlueprintId = CreateVariantLookup(blueprintsById.Values);
		}

		/// <inheritdoc />
		public IBlueprint GetBlueprint(BlueprintId blueprintId)
		{
			if (!TryGetBlueprint(blueprintId, out IBlueprint blueprint))
			{
				throw new ArgumentException(
					$"Cannot find {nameof(Blueprint)} for {nameof(BlueprintId)} {blueprintId}.",
					nameof(blueprintId));
			}

			return blueprint;
		}

		/// <inheritdoc />
		public bool TryGetBlueprint(BlueprintId blueprintId, out IBlueprint blueprint)
		{
			return blueprintsById.TryGetValue(blueprintId, out blueprint);
		}

		/// <inheritdoc />
		public IEnumerable<IBlueprint> GetVariants(BlueprintId blueprintId)
		{
			if (!TryGetVariantsById(blueprintId, out Dictionary<VariantId, IBlueprint> variantsById))
			{
				return Array.Empty<IBlueprint>();
			}

			return variantsById.Values;
		}

		/// <inheritdoc />
		public bool HasVariant(BlueprintId blueprintId, VariantId variantId)
		{
			if (!TryGetVariantsById(blueprintId, out Dictionary<VariantId, IBlueprint> variantsById))
			{
				return false;
			}

			return variantsById.ContainsKey(variantId);
		}

		/// <inheritdoc />
		public IBlueprint GetVariant(BlueprintId blueprintId, VariantId variantId)
		{
			if (!TryGetVariant(blueprintId, variantId, out IBlueprint blueprint))
			{
				throw new ArgumentException(
					$"{nameof(Blueprint)} {blueprintId} has no variant {variantId}.",
					nameof(variantId));
			}

			return blueprint;
		}

		/// <inheritdoc />
		public bool TryGetVariant(BlueprintId blueprintId, VariantId variantId, out IBlueprint blueprint)
		{
			if (!TryGetVariantsById(blueprintId, out Dictionary<VariantId, IBlueprint> variantsById))
			{
				blueprint = null;
				return false;
			}

			return variantsById.TryGetValue(variantId, out blueprint);
		}

		private bool TryGetVariantsById(BlueprintId blueprintId, out Dictionary<VariantId, IBlueprint> variantsById)
		{
			if (!TryGetBlueprint(blueprintId, out IBlueprint blueprint))
			{
				variantsById = null;
				return false;
			}

			// Support request on base of a variant for now. Data errors should already have recognized during initialization.
			BlueprintId variantParentBlueprintId = blueprint.VariantId == VariantId.Invalid
				                                       ? blueprint.Id
				                                       : blueprint.Parent?.Id ?? BlueprintId.Invalid;

			if (variantParentBlueprintId == BlueprintId.Invalid
			    || !variantsByParentBlueprintId.TryGetValue(variantParentBlueprintId, out variantsById))
			{
				variantsById = null;
				return false;
			}

			return true;
		}

		private Dictionary<BlueprintId, IBlueprint> CreateBlueprintLookup(
			IEnumerable<BlueprintDefinition> blueprintDefinitions)
		{
			var blueprintLookup = new Dictionary<BlueprintId, IBlueprint>();

			foreach (BlueprintDefinition definition in blueprintDefinitions)
			{
				if (definition.id == BlueprintId.Invalid)
				{
					throw new ArgumentException(
						$"{nameof(BlueprintDefinition)} {definition.name} has an invalid {nameof(BlueprintId)}.",
						nameof(blueprintDefinitions));
				}

				if (blueprintLookup.TryGetValue(definition.id, out IBlueprint otherBlueprint))
				{
					throw new ArgumentException(
						$"{nameof(BlueprintDefinition)} {definition.name} has same {nameof(BlueprintId)} ({definition.id}) as {nameof(BlueprintDefinition)} {otherBlueprint.Name}.",
						nameof(blueprintDefinitions));
				}

				blueprintLookup.Add(definition.id, new Blueprint(definition, this));
			}

			return blueprintLookup;
		}

		private Dictionary<BlueprintId, Dictionary<VariantId, IBlueprint>> CreateVariantLookup(
			IEnumerable<IBlueprint> blueprints)
		{
			var variantLookup = new Dictionary<BlueprintId, Dictionary<VariantId, IBlueprint>>();

			foreach (IBlueprint blueprint in blueprints)
			{
				if (blueprint.VariantId == VariantId.Invalid)
				{
					continue;
				}

				if (blueprint.Parent == null)
				{
					throw new ArgumentException(
						$"{nameof(BlueprintDefinition)} {blueprint.Name} has a {nameof(VariantId)} ({blueprint.VariantId}), but has no parent!",
						nameof(blueprints));
				}

				if (!variantLookup.TryGetValue(
					    blueprint.Parent.Id,
					    out Dictionary<VariantId, IBlueprint> blueprintsByVariantId))
				{
					blueprintsByVariantId = new Dictionary<VariantId, IBlueprint>();
					variantLookup.Add(blueprint.Parent.Id, blueprintsByVariantId);
				}

				blueprintsByVariantId.Add(blueprint.VariantId, blueprint);
			}

			return variantLookup;
		}
	}
}
