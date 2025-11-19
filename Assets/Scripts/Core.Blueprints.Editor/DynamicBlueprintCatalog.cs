using System;
using System.Collections.Generic;
using Core.Blueprints.Editor.Models;
using Core.Blueprints.Inheritance;

namespace Core.Blueprints.Editor
{
	/// <summary>
	/// This catalog creates the <see cref="IBlueprint"/>s dynamically when being requested based on the injected <see cref="BlueprintEditorModel"/>.<br/>
	/// </summary>
	/// <remarks>
	/// The created <see cref="IBlueprint"/>s are snapshots of the current state of the <see cref="BlueprintEditorModel"/> and wont be updated <br/>
	/// when the blueprints are edited in the <see cref="BlueprintEditorWindow{TModel,TWindow}"/>.<br/>
	/// <br/>
	/// Keep in mind that the variants of the created <see cref="IBlueprint"/> will also be created dynamically when being requested.
	/// </remarks>
	public class DynamicBlueprintCatalog : IBlueprintCatalog
	{
		/// <inheritdoc />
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

		private readonly BlueprintCatalogModel catalogModel;

		public DynamicBlueprintCatalog(BlueprintCatalogModel catalogModel)
		{
			this.catalogModel = catalogModel;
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
			if (!catalogModel.HasBlueprintWithId(blueprintId))
			{
				blueprint = null;
				return false;
			}

			blueprint = CreateBlueprintSnapshot(blueprintId);
			return true;
		}

		/// <inheritdoc />
		public IEnumerable<IBlueprint> GetVariants(BlueprintId blueprintId)
		{
			if (!catalogModel.HasBlueprintWithId(blueprintId))
			{
				return Array.Empty<IBlueprint>();
			}

			return CreateBlueprintVariantsSnapshot(blueprintId).Values;
		}

		/// <inheritdoc />
		public bool HasVariant(BlueprintId blueprintId, VariantId variantId)
		{
			return CreateBlueprintVariantsSnapshot(blueprintId).ContainsKey(variantId);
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
			Dictionary<VariantId, IBlueprint> variantsById = CreateBlueprintVariantsSnapshot(blueprintId);
			return variantsById.TryGetValue(variantId, out blueprint);
		}

		private IBlueprint CreateBlueprintSnapshot(BlueprintId id)
		{
			BlueprintDefinition blueprintDefinition = BlueprintCatalogConverter.Convert(id, catalogModel.Blueprints);
			return new Blueprint(blueprintDefinition, this);
		}

		private Dictionary<VariantId, IBlueprint> CreateBlueprintVariantsSnapshot(BlueprintId id)
		{
			BlueprintId parentId;
			if (catalogModel.TryGetBlueprint(id, out IBlueprintModel blueprintToGetVariants))
			{
				if (blueprintToGetVariants.IsVariant)
				{
					parentId = blueprintToGetVariants.ParentId;
				}
			}
			else
			{
				parentId = id;
			}

			var variantLookup = new Dictionary<VariantId, IBlueprint>();
			foreach (InheritanceBlueprintDefinition blueprint in catalogModel.Blueprints)
			{
				if (blueprint.definition.variantId == VariantId.Invalid)
				{
					continue;
				}

				if (blueprint.definition.parentId == BlueprintId.Invalid)
				{
					throw new ArgumentException(
						$"{nameof(BlueprintDefinition)} {blueprint.definition.name} has a {nameof(VariantId)} ({blueprint.definition.variantId}), but has no parent!");
				}

				if (blueprint.definition.parentId == parentId)
				{
					IBlueprint newBlueprint = CreateBlueprintSnapshot(blueprint.definition.id);
					variantLookup.Add(blueprint.definition.variantId, newBlueprint);
				}
			}

			return variantLookup;
		}
	}
}
