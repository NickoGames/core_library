using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using Core.Blueprints.Editor.Models.Editor;
using Core.Blueprints.Editor.Serialization;
using Core.Blueprints.Inheritance;
using Core.Disposing;
using Core.Events;
using Unity.Core.Editor.ClassRendering;
using Unity.Core.Editor.Events;
using UnityEditor;

namespace Core.Blueprints.Editor.Models
{
	public class BlueprintCatalogModel : IBlueprintCatalogModel, IBlueprintCatalogSnapshotProvider, IDisposable
	{
		/// <inheritdoc />
		public IEvent<IBlueprintModel> OnBlueprintCreated => onBlueprintCreated;
		private readonly MultiRegisterEvent<IBlueprintModel> onBlueprintCreated = new();

		/// <inheritdoc />
		public IEvent<IBlueprintModel> OnBlueprintDeleted => onBlueprintDeleted;
		private readonly MultiRegisterEvent<IBlueprintModel> onBlueprintDeleted = new();

		/// <inheritdoc />
		public IEvent OnDataReloaded => onDataReloaded;
		private readonly MultiRegisterEvent onDataReloaded = new();

		public IEvent<IBlueprintModel> OnBlueprintBecameDirty => onBlueprintBecameDirty;
		private readonly MultiRegisterEvent<IBlueprintModel> onBlueprintBecameDirty = new();

		/// <inheritdoc cref="IBlueprintCatalogSnapshotProvider"/>
		public IEnumerable<InheritanceBlueprintDefinition> Blueprints => blueprintsById.Values;

		/// <inheritdoc />
		public IEnumerable<IInvalidComponentModel> InvalidComponents => invalidComponentModels;

		/// <inheritdoc />
		public IEnumerable<IMissingComponentModel> MissingComponents => missingComponentModels;

		private readonly IEditorInheritanceBlueprintLoader blueprintLoader;
		private readonly ComponentDefinitionSource[] componentDefinitionSources;
		private readonly IEditorEventHub eventHub;

		private readonly Dictionary<BlueprintId, BlueprintModel> blueprintModelsById = new();
		private readonly Dictionary<BlueprintId, InheritanceBlueprintDefinition> blueprintsById = new();

		private readonly DisposableList<InvalidComponentModel> invalidComponentModels = new();
		private readonly DisposableList<MissingComponentModel> missingComponentModels = new();

		public BlueprintCatalogModel(
			IEditorInheritanceBlueprintLoader blueprintLoader,
			ComponentDefinitionSource[] componentDefinitionSources,
			IEditorEventHub eventHub)
		{
			this.blueprintLoader = blueprintLoader;
			this.eventHub = eventHub;
			this.componentDefinitionSources = componentDefinitionSources;

			eventHub.OnAssetsEdited.Register(Reload);

			Reload();
		}

		/// <inheritdoc />
		public void Dispose()
		{
			eventHub.OnAssetsEdited.Unregister(Reload);

			foreach (BlueprintModel blueprintModel in blueprintModelsById.Values)
			{
				blueprintModel.OnDirty.Unregister(BlueprintBecomeDirty);
				blueprintModel.Dispose();
			}
		}

		/// <inheritdoc />
		public IBlueprintModel GetBlueprint(BlueprintId id)
		{
			if (blueprintModelsById.TryGetValue(id, out BlueprintModel blueprintModel))
			{
				return blueprintModel;
			}

			throw new ArgumentException(
				$"{nameof(BlueprintEditorModel)} has no {nameof(IBlueprintModel)} for id {id}.");
		}

		/// <inheritdoc />
		public bool TryGetBlueprint(BlueprintId id, out IBlueprintModel blueprint)
		{
			if (blueprintModelsById.TryGetValue(id, out BlueprintModel blueprintModelImplementation))
			{
				blueprint = blueprintModelImplementation;
				return true;
			}

			blueprint = null;
			return false;
		}

		/// <summary>
		/// Tries to get the <see cref="InheritanceBlueprintDefinition"/> with the given id.
		/// </summary>
		/// <param name="id">Id of the blueprint to get.</param>
		/// <param name="blueprint">The blueprint in case it was found.</param>
		public bool TryGetBlueprint(BlueprintId id, out InheritanceBlueprintDefinition blueprint)
		{
			return blueprintsById.TryGetValue(id, out blueprint);
		}

		/// <inheritdoc />
		public IEnumerable<IBlueprintModel> GetBlueprints(
			BlueprintSearchFilter searchFilter = BlueprintSearchFilter.All)
		{
			var result = new HashSet<IBlueprintModel>();

			switch (searchFilter)
			{
				case BlueprintSearchFilter.All:
					foreach (BlueprintModel blueprintModel in blueprintModelsById.Values)
					{
						result.Add(blueprintModel);
					}
					break;
				case BlueprintSearchFilter.BaseParents:
					foreach (BlueprintModel blueprintModel in blueprintModelsById.Values)
					{
						if (blueprintModel.ParentId == BlueprintId.Invalid)
						{
							result.Add(blueprintModel);
						}
					}
					break;
				case BlueprintSearchFilter.FullChildren:
					foreach (BlueprintModel blueprintModel in blueprintModelsById.Values)
					{
						if (blueprintModel.ChildCount == 0 && !blueprintModel.IsVariant)
						{
							result.Add(blueprintModel);
						}
					}
					break;
				case BlueprintSearchFilter.Variants:
					foreach (BlueprintModel blueprintModel in blueprintModelsById.Values)
					{
						if (blueprintModel.IsVariant)
						{
							result.Add(blueprintModel);
						}
					}
					break;
				case BlueprintSearchFilter.FullChildrenAndVariants:
					foreach (BlueprintModel blueprintModel in blueprintModelsById.Values)
					{
						if ((blueprintModel.ChildCount == 0 && blueprintModel.VariantCount == 0)
						    || blueprintModel.IsVariant)
						{
							result.Add(blueprintModel);
						}
					}
					break;

				default:
					throw new ArgumentOutOfRangeException(nameof(searchFilter), searchFilter, null);
			}

			return result;
		}

		/// <inheritdoc />
		public bool HasBlueprintWithName(string name)
		{
			foreach (BlueprintModel blueprint in blueprintModelsById.Values)
			{
				if (!blueprint.IsVariant && blueprint.Name == name)
				{
					return true;
				}
			}

			return false;
		}

		/// <inheritdoc />
		public bool HasBlueprintWithId(BlueprintId id)
		{
			return blueprintModelsById.ContainsKey(id);
		}

		/// <inheritdoc />
		public IBlueprintModel CreateBlueprint()
		{
			return CreateBlueprint(null);
		}

		/// <inheritdoc />
		public IBlueprintModel CreateBlueprint(IBlueprintModel parentBlueprint)
		{
			return CreateBlueprint(parentBlueprint, CreateRandomName());
		}

		/// <inheritdoc />
		public IBlueprintModel CreateBlueprint(
			IBlueprintModel parentBlueprint,
			string blueprintName)
		{
			if (parentBlueprint is { VariantCount: > 0 })
			{
				if (EditorUtility.DisplayDialog(
					    "Warning",
					    $"Blueprints with variants cannot have children. The {parentBlueprint.VariantCount} variants of {parentBlueprint.Name} will deleted",
					    "Ok",
					    "Abort"))
				{
					foreach (IBlueprintModel variant in parentBlueprint.Variants.ToArray())
					{
						DeleteBlueprintInternal(variant);
					}
				}
				else
				{
					return null;
				}
			}

			var newBlueprint = new InheritanceBlueprintDefinition
			{
				definition = new BlueprintDefinition
				{
					id = new BlueprintId(Guid.NewGuid().ToString()),
					parentId = parentBlueprint?.Id ?? BlueprintId.Invalid,
					name = blueprintName,
					components = DuplicateComponents(parentBlueprint?.Id ?? BlueprintId.Invalid)
				},
				setFields = new HashSet<FieldInfo>()
			};
			BlueprintModel newBlueprintModel = CreateBlueprintModel(newBlueprint);

			blueprintsById.Add(newBlueprint.definition.id, newBlueprint);
			blueprintLoader.SaveBlueprint(newBlueprint);

			onBlueprintCreated.Invoke(newBlueprintModel);
			return newBlueprintModel;
		}

		/// <inheritdoc />
		public IBlueprintModel CreateVariant(IBlueprintModel parent)
		{
			return CreateVariant(parent, CreateVariantId(parent.Id));
		}

		/// <inheritdoc />
		public IBlueprintModel CreateVariant(IBlueprintModel parent, VariantId variantId)
		{
			var variantBlueprint = new InheritanceBlueprintDefinition
			{
				definition = new BlueprintDefinition
				{
					id = new BlueprintId(Guid.NewGuid().ToString()),
					parentId = parent.Id,
					variantId = variantId,
					name = parent.Name,
					components = DuplicateComponents(parent.Id)
				},
				setFields = new HashSet<FieldInfo>()
			};
			BlueprintModel variantModel = CreateBlueprintModel(variantBlueprint);

			blueprintsById.Add(variantBlueprint.definition.id, variantBlueprint);
			blueprintLoader.SaveBlueprint(variantBlueprint);

			onBlueprintCreated.Invoke(variantModel);
			return variantModel;
		}

		/// <inheritdoc />
		public IBlueprintModel DuplicateBlueprint(IBlueprintModel blueprint)
		{
			BlueprintModel existingBlueprint = blueprintModelsById[blueprint.Id];

			var duplicatedBlueprint = new InheritanceBlueprintDefinition
			{
				definition = new BlueprintDefinition
				{
					id = new BlueprintId(Guid.NewGuid().ToString()),
					parentId = existingBlueprint.ParentId,
					name = CreateCopyName(existingBlueprint),
					components = DuplicateComponents(existingBlueprint.Id)
				},
				setFields = new HashSet<FieldInfo>()
			};
			BlueprintModel duplicatedBlueprintModel = CreateBlueprintModel(duplicatedBlueprint);

			blueprintsById.Add(duplicatedBlueprint.definition.id, duplicatedBlueprint);
			blueprintLoader.SaveBlueprint(duplicatedBlueprint);

			onBlueprintCreated.Invoke(duplicatedBlueprintModel);
			return duplicatedBlueprintModel;
		}

		/// <inheritdoc />
		public void DeleteBlueprint(IBlueprintModel blueprint)
		{
			string message = !blueprint.IsVariant
				                 ? $"Are you sure you want to delete the blueprint \"{blueprint.Name}\" and its {blueprint.VariantCount} variants?"
				                 : $"Are you sure you want to delete the variant {blueprint.VariantId.StringValue} of the blueprint \"{blueprint.GetParent().Name}\"?";

			if (!EditorUtility.DisplayDialog(
				    "Confirm",
				    message,
				    "Delete",
				    "Abort"))
			{
				return;
			}

			DeleteBlueprintInternal(blueprint);
		}

		private void DeleteBlueprintInternal(IBlueprintModel blueprint)
		{
			BlueprintModel blueprintModel = blueprintModelsById[blueprint.Id];
			blueprintModel.OnDirty.Unregister(BlueprintBecomeDirty);
			blueprintModel.Dispose();

			blueprintLoader.DeleteBlueprint(blueprintsById[blueprint.Id]);

			blueprintModelsById.Remove(blueprint.Id);
			blueprintsById.Remove(blueprintModel.Id);

			foreach (IBlueprintModel child in blueprintModel.Children)
			{
				DeleteBlueprintInternal(child);
			}

			foreach (IBlueprintModel variant in blueprintModel.Variants)
			{
				DeleteBlueprintInternal(variant);
			}

			onBlueprintDeleted.Invoke(blueprint);
		}

		/// <inheritdoc />
		public void Reload()
		{
			foreach (BlueprintModel blueprint in blueprintModelsById.Values)
			{
				blueprint.Dispose();
			}
			blueprintsById.Clear();
			blueprintModelsById.Clear();

			invalidComponentModels.Dispose();
			missingComponentModels.Dispose();

			IBlueprintLoadingResult blueprintLoadingResult = blueprintLoader.LoadBlueprintsAdvanced();

			foreach (InheritanceBlueprintDefinition blueprint in blueprintLoadingResult.Blueprints)
			{
				blueprintsById.Add(blueprint.definition.id, blueprint);
				CreateBlueprintModel(blueprint);
			}

			foreach (InvalidComponentInfo invalidComponent in blueprintLoadingResult.InvalidComponents)
			{
				invalidComponentModels.Add(new InvalidComponentModel(invalidComponent, componentDefinitionSources));
			}

			foreach (MissingComponentInfo missingComponent in blueprintLoadingResult.MissingComponents)
			{
				missingComponentModels.Add(new MissingComponentModel(missingComponent, componentDefinitionSources));
			}

			onDataReloaded.Invoke();
		}

		/// <inheritdoc />
		public IBlueprintCatalog CreateSnapshot()
		{
			return new DynamicBlueprintCatalog(this);
		}

		/// <inheritdoc />
		public void Resolve()
		{
			var resolveComponentInfos = new List<ComponentResolvingInfo>();
			var resolveFieldInfos = new List<FieldResolvingInfo>();

			foreach (InvalidComponentModel invalidComponentModel in invalidComponentModels)
			{
				foreach (IInvalidFieldModel invalidFieldModel in invalidComponentModel.InvalidFields)
				{
					var resolvingInfo = new FieldResolvingInfo(
						invalidFieldModel.ComponentType,
						invalidFieldModel.Name,
						invalidFieldModel.ResolvingMethod,
						invalidFieldModel.ResolvedField);

					resolveFieldInfos.Add(resolvingInfo);
				}
			}

			foreach (MissingComponentModel missingComponentModel in missingComponentModels)
			{
				var resolveComponentInfo = new ComponentResolvingInfo(
					missingComponentModel.Name,
					missingComponentModel.ResolvingMethod,
					missingComponentModel.ResolvedType);
				resolveComponentInfos.Add(resolveComponentInfo);

				foreach (IInvalidFieldModel invalidFieldModel in missingComponentModel.InvalidFields)
				{
					var resolvingInfo = new FieldResolvingInfo(
						invalidFieldModel.ComponentType,
						invalidFieldModel.Name,
						invalidFieldModel.ResolvingMethod,
						invalidFieldModel.ResolvedField);

					resolveFieldInfos.Add(resolvingInfo);
				}
			}

			blueprintLoader.ResolveBlueprints(resolveComponentInfos, resolveFieldInfos);
			Reload();
		}

		private void BlueprintBecomeDirty(BlueprintModel blueprint)
		{
			onBlueprintBecameDirty.Invoke(blueprint);

			blueprintLoader.SaveBlueprint(blueprintsById[blueprint.Id]);
			blueprint.UnsetDirty();
		}

		private BlueprintModel CreateBlueprintModel(InheritanceBlueprintDefinition blueprint)
		{
			var model = new BlueprintModel(blueprint, this);
			model.OnDirty.Register(BlueprintBecomeDirty);

			blueprintModelsById.Add(blueprint.definition.id, model);
			return model;
		}

		private IComponentDefinition[] DuplicateComponents(BlueprintId parentId)
		{
			if (parentId == BlueprintId.Invalid)
			{
				return Array.Empty<IComponentDefinition>();
			}

			BlueprintModel parent = blueprintModelsById[parentId];
			IComponentModel[] parentComponents = parent.GetComponents().ToArray();

			var result = new IComponentDefinition[parentComponents.Length];
			for (int i = 0; i < result.Length; i++)
			{
				result[i] = (IComponentDefinition)Activator.CreateInstance(parentComponents[i].DefinitionType);
			}

			return result;
		}

		private VariantId CreateVariantId(BlueprintId parentId)
		{
			BlueprintModel parent = blueprintModelsById[parentId];
			var idBuilder = new StringBuilder("variant");

			var existingVariantIds = new HashSet<string>();
			foreach (IBlueprintModel variant in parent.Variants)
			{
				existingVariantIds.Add(variant.VariantId.StringValue);
			}

			if (!existingVariantIds.Contains(idBuilder.ToString()))
			{
				return new VariantId(idBuilder.ToString());
			}

			idBuilder.Append("_");
			for (int i = 0; i < int.MaxValue; i++)
			{
				idBuilder.Append(i);

				if (existingVariantIds.Contains(idBuilder.ToString()))
				{
					int length = i.ToString().Length;

					idBuilder.Remove(idBuilder.Length - length, length);
					continue;
				}

				break;
			}

			return new VariantId(idBuilder.ToString());
		}

		private string CreateRandomName()
		{
			var sb = new StringBuilder("New Blueprint");

			if (!HasBlueprintWithName(sb.ToString()))
			{
				return sb.ToString();
			}

			sb.Append("_");
			for (int i = 0; i < int.MaxValue; i++)
			{
				sb.Append(i);

				if (HasBlueprintWithName(sb.ToString()))
				{
					int length = i.ToString().Length;

					sb.Remove(sb.Length - length, length);
					continue;
				}

				break;
			}

			return sb.ToString();
		}

		private string CreateCopyName(BlueprintModel blueprintModel)
		{
			var sb = new StringBuilder(blueprintModel.Name);
			while (HasBlueprintWithName(sb.ToString()))
			{
				sb.Append("_copy");
			}

			return sb.ToString();
		}
	}
}
