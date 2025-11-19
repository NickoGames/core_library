using System;
using System.Collections.Generic;
using System.Linq;
using Core.Blueprints;
using Core.Blueprints.Editor;
using Core.Blueprints.Editor.Models;
using Core.ECS.Editor.Models;
using Unity.Core.Editor.Popups;
using UnityEngine;

namespace Core.ECS.Editor.Hierarchy
{
	/// <summary>
	/// Presenter of the <see cref="Hierarchy"/>.
	/// </summary>
	public class HierarchyPresenter : IDisposable
	{
		public IEcsEditorModel Model { get; }
		public IHierarchyView View { get; }

		private readonly Dictionary<IEntityStateModel, EntryPresenter> entryPresenterByEntityModel = new();
		private IEcsStateModel displayedState;

		public HierarchyPresenter(IEcsEditorModel model, IHierarchyView view)
		{
			Model = model;
			View = view;

			View.SetCreateEntityButtonEnabled = Model.Settings.CreateEntities;

			View.OnCreateEntity.Register(CreateEntity);
			View.OnSearchValueChanged.Register(UpdateEntries);
		}

		/// <inheritdoc />
		public void Dispose()
		{
			View.OnCreateEntity.Unregister(CreateEntity);
			View.OnSearchValueChanged.Unregister(UpdateEntries);

			ClearPresenter();
		}

		/// <summary>
		/// Sets the <see cref="IEcsStateModel"/> to display the <see cref="IEntityStateModel"/>s from.
		/// </summary>
		/// <param name="ecsState"></param>
		public void SetEcsState(IEcsStateModel ecsState)
		{
			ClearPresenter();

			displayedState?.OnEntityCreated.Unregister(CreateEntry);
			displayedState = ecsState;
			displayedState.OnEntityCreated.Register(CreateEntry);

			foreach (IEntityStateModel entityState in displayedState.Entities)
			{
				CreateEntry(entityState);
			}
		}

		/// <summary>
		/// Sets the hierarchy to display no ecs state.
		/// </summary>
		public void SetNoEcsState()
		{
			ClearPresenter();
		}

		private void UpdateEntries(string searchValue = null)
		{
			foreach (EntryPresenter presenter in entryPresenterByEntityModel.Values)
			{
				presenter.IsVisible = NameAppliesSearchValue(presenter.Model.Name, searchValue);
			}
		}

		private void CreateEntry(IEntityStateModel entity)
		{
			entity.OnDelete.Register(RemoveEntry);

			IEntryView view = View.CreateEntry(entity.Id);
			var presenter = new EntryPresenter(entity, view);
			presenter.IsVisible = NameAppliesSearchValue(presenter.Model.Name, View.SearchValue);

			entryPresenterByEntityModel.Add(entity, presenter);
		}

		private void RemoveEntry(IEntityStateModel entity)
		{
			if (!entryPresenterByEntityModel.ContainsKey(entity))
			{
				return;
			}

			EntryPresenter presenter = entryPresenterByEntityModel[entity];
			presenter.Dispose();

			View.DeleteEntry(entity.Id);

			entryPresenterByEntityModel.Remove(entity);
		}

		private bool NameAppliesSearchValue(string name, string searchValue)
		{
			string upperSearchValue = string.IsNullOrEmpty(searchValue) ? string.Empty : searchValue.ToUpper();

			return string.IsNullOrEmpty(searchValue)
			       || name.ToUpper().Contains(upperSearchValue);
		}

		private void CreateEntity()
		{
			IBlueprintModel[] blueprints = Model.Catalog
			                                    .GetBlueprints(BlueprintSearchFilter.FullChildrenAndVariants)
			                                    .ToArray();
			var searchItems = new SearchItem[blueprints.Length];

			for (int i = 0; i < blueprints.Length; i++)
			{
				IBlueprintModel blueprint = blueprints[i];
				string blueprintName = CreateBlueprintName(blueprint);

				searchItems[i] = new SearchItem(
					blueprintName,
					() => { displayedState.CreateEntity(blueprint.Id); });
			}

			EditorPopupProvider.CreateSearchPopup(
				new SearchPopupConfiguration
				{
					Caption = "Select Blueprint",
					Width = 200,
					Height = 300,
					MouseAlignment = PopupMouseAlignment.BottomLeft,
					Items = searchItems
				});
		}

		private static string CreateBlueprintName(IBlueprintModel blueprintModel)
		{
			return blueprintModel.VariantId == VariantId.Invalid
				       ? blueprintModel.Name
				       : $"{blueprintModel.Name} [{blueprintModel.VariantId.StringValue}]";
		}

		private void ClearPresenter()
		{
			foreach (EntryPresenter entryPresenter in entryPresenterByEntityModel.Values)
			{
				entryPresenter.Model.OnDelete.Unregister(RemoveEntry);
				entryPresenter.Dispose();
			}

			entryPresenterByEntityModel.Clear();
			View.ClearEntries();
		}
	}
}
