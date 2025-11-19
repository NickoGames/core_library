using System;
using System.Collections.Generic;
using System.Reflection;
using Core.Blueprints;
using Core.Blueprints.Editor.Models;
using Core.ECS.States;
using Core.ECS.Systems;
using Core.Events;
using Unity.Core.Editor.ClassRendering;
using Unity.Core.Editor.Events;

namespace Core.ECS.Editor.Models
{
	/// <inheritdoc cref="IEcsEditorModel"/>>
	public class EcsEditorModel : IEcsEditorModel, IDisposable
	{
		/// <inheritdoc />
		public IEvent<IEcsStateModel> OnStateCreated => onStateCreated;
		private readonly MultiRegisterEvent<IEcsStateModel> onStateCreated = new();

		/// <inheritdoc />
		public IEvent<IEcsStateModel> OnSelectedStateChanged => onSelectedStateChanged;
		private readonly MultiRegisterEvent<IEcsStateModel> onSelectedStateChanged = new();

		/// <inheritdoc />
		public IEvent OnDataReloaded => onDataReload;
		private readonly MultiRegisterEvent onDataReload = new();

		/// <inheritdoc />
		public IEvent<bool> OnShowHiddenFieldsChanged => onShowHiddenFieldsChanged;
		private readonly MultiRegisterEvent<bool> onShowHiddenFieldsChanged = new();

		/// <inheritdoc/>
		public IEnumerable<IEcsStateModel> EcsStates => ecsStateModelsById.Values;

		/// <inheritdoc />
		public IEcsStateModel SelectedState { get; private set; }

		/// <inheritdoc />
		public int EcsStateCount => ecsStateModelsById.Count;

		/// <inheritdoc />
		public IBlueprintCatalogModel Catalog { get; }

		/// <inheritdoc />
		public RendererProvider RendererProvider { get; }

		/// <inheritdoc />
		public IEcsEditorSettings Settings { get; }

		/// <inheritdoc />
		public bool ShowHiddenFields
		{
			get { return showHiddenFields; }
			set
			{
				showHiddenFields = value;
				onShowHiddenFieldsChanged.Invoke(showHiddenFields);
			}
		}
		private bool showHiddenFields;

		private readonly Dictionary<EcsStateId, EcsStateModel> ecsStateModelsById = new();
		private readonly Dictionary<Type, Type> componentStateTypesByDefinitionInterfaceTypes = new();

		private readonly IEcsStateLoader ecsStateLoader;
		private readonly OpenBlueprintEditorDelegate openBlueprintEditorDelegate;
		private readonly IEditorEventHub eventHub;

		public EcsEditorModel(
			IEcsStateLoader ecsStateLoader,
			IBlueprintCatalogModel catalog,
			RendererProvider rendererProvider,
			IEcsEditorSettings settings,
			OpenBlueprintEditorDelegate openBlueprintEditorDelegate,
			IEditorEventHub eventHub)
		{
			this.ecsStateLoader = ecsStateLoader;
			this.Catalog = catalog;
			this.RendererProvider = rendererProvider;
			this.Settings = settings;
			this.openBlueprintEditorDelegate = openBlueprintEditorDelegate;
			this.eventHub = eventHub;

			eventHub.OnAssetsEdited.Register(Reload);

			LoadComponentStateTypes();
			LoadEcsStateModels();
			ValidateEcsStates();
		}

		/// <inheritdoc />
		public void Dispose()
		{
			eventHub.OnAssetsEdited.Unregister(Reload);

			foreach (EcsStateModel cityStateBlueprint in ecsStateModelsById.Values)
			{
				cityStateBlueprint.OnDelete.Unregister(RemoveEcsState);
			}
		}

		/// <inheritdoc />
		public void CreateEcsState(string name)
		{
			var ecsState = new EcsState
			{
				id = new EcsStateId(Guid.NewGuid().ToString()),
				name = name,
				tags = Array.Empty<string>(),
				entityStates = new List<EntityState>(),
			};

			EcsStateModel newModel = CreateEcsStateModel(ecsState);
			newModel.IsSelected = true;

			onStateCreated.Invoke(newModel);
			ecsStateLoader.Save(ecsState);
		}

		/// <inheritdoc />
		public bool HasEcsStateWithName(string name)
		{
			foreach (IEcsStateModel ecsState in EcsStates)
			{
				if (ecsState.Name == name)
				{
					return true;
				}
			}

			return false;
		}

		/// <inheritdoc />
		public bool TryCreateComponentStateForDefinitionType(Type definitionType, out IComponentState component)
		{
			if (TryGetComponentStateTypeForDefinitionType(definitionType, out Type stateType))
			{
				component = (IComponentState)Activator.CreateInstance(stateType);
				return true;
			}

			component = null;
			return false;
		}

		/// <inheritdoc />
		public bool TryGetComponentStateTypeForDefinitionType(Type definitionType, out Type stateType)
		{
			foreach (Type definitionInterfaceType in componentStateTypesByDefinitionInterfaceTypes.Keys)
			{
				if (definitionInterfaceType.IsAssignableFrom(definitionType))
				{
					stateType = componentStateTypesByDefinitionInterfaceTypes[definitionInterfaceType];
					return true;
				}
			}

			stateType = null;
			return false;
		}

		/// <inheritdoc />
		public void Reload()
		{
			EcsStateId selectedStateId = EcsStateId.Invalid;
			EntityId selectedEntityId = EntityId.Invalid;
			var foldingCache = new Dictionary<Type, bool>();

			if (SelectedState != null)
			{
				selectedStateId = SelectedState.Id;

				if (SelectedState.SelectedEntity != null)
				{
					selectedEntityId = SelectedState.SelectedEntity.Id;

					foreach (IComponentStateModel component in SelectedState.SelectedEntity.Components)
					{
						foldingCache.Add(component.ComponentStateType, component.IsUnfolded);
					}
				}
			}

			foreach (EcsStateModel cityStateBlueprint in ecsStateModelsById.Values)
			{
				cityStateBlueprint.OnDelete.Unregister(RemoveEcsState);
			}
			ecsStateModelsById.Clear();

			LoadEcsStateModels();
			ValidateEcsStates();

			foreach (IEcsStateModel ecsState in EcsStates)
			{
				if (ecsState.Id == selectedStateId)
				{
					if (ecsState.TryGetEntity(selectedEntityId, out IEntityStateModel entityToSelect))
					{
						entityToSelect.IsSelected = true;

						foreach (IComponentStateModel component in entityToSelect.Components)
						{
							if (foldingCache.TryGetValue(component.ComponentStateType, out bool isUnfolded))
							{
								component.IsUnfolded = isUnfolded;
							}
						}
					}

					ecsState.IsSelected = true;
					break;
				}
			}

			onDataReload.Invoke();
		}

		/// <inheritdoc />
		public void OpenBlueprintInEditor(BlueprintId blueprintId)
		{
			openBlueprintEditorDelegate.Invoke(blueprintId);
		}

		private void LoadEcsStateModels()
		{
			bool selected = false;
			foreach (EcsState ecsState in ecsStateLoader.LoadAll())
			{
				EcsStateModel model = CreateEcsStateModel(ecsState);

				if (!selected)
				{
					model.IsSelected = true;
					selected = true;
				}
			}
		}

		private void ValidateEcsStates()
		{
			foreach (EcsStateModel ecsState in ecsStateModelsById.Values)
			{
				foreach (IEntityStateModel entityState in ecsState.Entities)
				{
					entityState.ValidateComponents();
				}
			}
		}

		private void LoadComponentStateTypes()
		{
			Type systemType = typeof(StateDefinitionComponentSystem<,,>);

			foreach (Assembly editorModelComponentAssembly in Settings.ComponentAssemblies)
			{
				foreach (Type type in editorModelComponentAssembly.GetTypes())
				{
					if (type.BaseType == null
					    || !type.BaseType.IsGenericType
					    || type.BaseType.GetGenericTypeDefinition() != systemType)
					{
						continue;
					}

					Type stateType = type.BaseType.GetGenericArguments()[1];
					Type definitionType = type.BaseType.GetGenericArguments()[2];

					componentStateTypesByDefinitionInterfaceTypes.Add(definitionType, stateType);
				}
			}
		}

		private EcsStateModel CreateEcsStateModel(EcsState ecsState)
		{
			var newModel = new EcsStateModel(ecsState, ecsStateLoader, this, RendererProvider);
			newModel.OnDelete.Register(RemoveEcsState);
			newModel.OnSelectionChanged.Register(SelectionChanged);

			ecsStateModelsById.Add(newModel.Id, newModel);

			return newModel;
		}

		private void SelectionChanged(IEcsStateModel ecsState, bool isSelected)
		{
			if (isSelected)
			{
				SelectedState = ecsState;
				onSelectedStateChanged.Invoke(SelectedState);
			}
		}

		private void RemoveEcsState(IEcsStateModel ecsState)
		{
			ecsStateModelsById[ecsState.Id].OnDelete.Unregister(RemoveEcsState);
			ecsStateModelsById[ecsState.Id].OnSelectionChanged.Unregister(SelectionChanged);

			ecsStateModelsById.Remove(ecsState.Id);

			if (ecsState.IsSelected)
			{
				foreach (EcsStateModel ecsStateModel in ecsStateModelsById.Values)
				{
					ecsStateModel.IsSelected = true;
					break;
				}
			}
		}
	}
}
