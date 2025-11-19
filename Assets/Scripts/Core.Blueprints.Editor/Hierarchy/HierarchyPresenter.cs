using System;
using System.Collections.Generic;
using System.Linq;
using Core.Blueprints.Editor.Hierarchy.Entry;
using Core.Blueprints.Editor.Models;
using Core.Blueprints.Editor.Models.Editor;
using Unity.Core.Editor.Windows;
using UnityEngine;

namespace Core.Blueprints.Editor.Hierarchy
{
	/// <summary>
	/// Presenter of the <see cref="Hierarchy"/>.
	/// </summary>
	public class HierarchyPresenter : BasePresenter<IBlueprintEditorModel, IHierarchyView>, IDisposable
	{
		private readonly Dictionary<IBlueprintModel, EntryPresenter> entryPresenterByBlueprint =
			new();

		public HierarchyPresenter(IBlueprintEditorModel model, IHierarchyView view) : base(model, view)
		{
			Model.OnHierarchyBlueprintSearchValueChanged.Register(SearchValueChanged);
			Model.Catalog.OnBlueprintCreated.Register(CreateEntryForNewBlueprint);
			Model.Catalog.OnBlueprintDeleted.Register(RemoveEntry);
			Model.Catalog.OnDataReloaded.Register(UpdateBlueprintList);

			View.OnBlueprintSearchValueChanged.Register(Model.SetHierarchyBlueprintSearchValue);
			View.OnCreateBlueprint.Register(CreateBlueprint);
			View.OnUnselectBlueprint.Register(UnselectBlueprint);

			View.BlueprintSearchValue = Model.HierarchyBlueprintSearchValue;
			UpdateBlueprintList();
		}

		/// <inheritdoc />
		public void Dispose()
		{
			Model.OnHierarchyBlueprintSearchValueChanged.Unregister(SearchValueChanged);
			Model.Catalog.OnBlueprintCreated.Unregister(CreateEntryForNewBlueprint);
			Model.Catalog.OnBlueprintDeleted.Unregister(RemoveEntry);
			Model.Catalog.OnDataReloaded.Unregister(UpdateBlueprintList);

			View.OnBlueprintSearchValueChanged.Unregister(Model.SetHierarchyBlueprintSearchValue);
			View.OnCreateBlueprint.Unregister(CreateBlueprint);
			View.OnUnselectBlueprint.Unregister(UnselectBlueprint);

			ClearList();
		}

		/// <summary>
		/// Selects the blueprint above the currently selected one.
		/// </summary>
		public void SelectBlueprintAbove()
		{
			if (Model.SelectedBlueprint == null)
			{
				return;
			}

			IEntryView selectedView =
				entryPresenterByBlueprint[Model.SelectedBlueprint.IsVariant
					                          ? Model.SelectedBlueprint.GetParent()
											  : Model.SelectedBlueprint]
					.View;

			if (View.TryGetViewAbove(selectedView, out IEntryView viewAbove))
			{
				foreach (EntryPresenter presenter in entryPresenterByBlueprint.Values)
				{
					if (presenter.View == viewAbove)
					{
						Model.SelectedBlueprint = presenter.Model;
					}
				}
			}
		}

		/// <summary>
		/// Selects the blueprint below the currently selected one.
		/// </summary>
		public void SelectBlueprintBelow()
		{
			if (Model.SelectedBlueprint == null)
			{
				return;
			}

			IEntryView selectedView =
				entryPresenterByBlueprint[Model.SelectedBlueprint.IsVariant
					                          ? Model.SelectedBlueprint.GetParent()
											  : Model.SelectedBlueprint]
					.View;

			if (View.TryGetViewBelow(selectedView, out IEntryView viewBelow))
			{
				foreach (EntryPresenter presenter in entryPresenterByBlueprint.Values)
				{
					if (presenter.View == viewBelow)
					{
						Model.SelectedBlueprint = presenter.Model;
					}
				}
			}
		}

		/// <summary>
		/// Sets the folding of the entry for the given blueprint.
		/// </summary>
		public void SetBlueprintFolding(IBlueprintModel blueprint, bool isUnfolded)
		{
			if (Model.SelectedBlueprint == null)
			{
				return;
			}

			if (entryPresenterByBlueprint.TryGetValue(blueprint, out EntryPresenter presenter))
			{
				presenter.View.IsUnfolded = isUnfolded;
			}
		}

		private void SearchValueChanged(string searchValue)
		{
			View.BlueprintSearchValue = searchValue;
			RefreshBlueprintList();
		}

		private void BlueprintParentChanged(IBlueprintModel blueprint)
		{
			int index = GetBlueprintIndex(blueprint);

			View.SetEntryParent(
				blueprint,
				blueprint,
				index);
		}

		private void BlueprintNameChanged(IBlueprintModel blueprint)
		{
			EntryPresenter presenter = entryPresenterByBlueprint[blueprint];
			int newIndex = GetBlueprintIndex(presenter.Model);

			View.SetEntryViewIndex(blueprint, newIndex);
		}

		private void CreateBlueprint()
		{
			if (Model.SelectedBlueprint != null)
			{
				Model.Catalog.CreateBlueprint(Model.SelectedBlueprint);
			}
			else
			{
				Model.Catalog.CreateBlueprint();
			}
		}

		private void UnselectBlueprint()
		{
			Model.SelectedBlueprint = null;
		}

		private int GetBlueprintIndex(IBlueprintModel blueprint)
		{
			EntryPresenter parentPresenter = GetParentPresenter(blueprint);
			int index = 0;

			foreach (EntryPresenter currentPresenter in entryPresenterByBlueprint.Values)
			{
				if (parentPresenter == GetParentPresenter(currentPresenter.Model))
				{
					if (string.Compare(blueprint.Name, currentPresenter.Model.Name) < 0)
					{
						return index;
					}

					index++;
				}
			}

			return index;
		}

		private EntryPresenter GetParentPresenter(IBlueprintModel blueprint)
		{
			if (blueprint.ParentId != BlueprintId.Invalid
			    && entryPresenterByBlueprint.TryGetValue(
				    blueprint.GetParent(),
				    out EntryPresenter parentPresenter))
			{
				return parentPresenter;
			}

			return null;
		}

#region Blueprint List
		private void UpdateBlueprintList()
		{
			ClearList();
			
			IEnumerable<IBlueprintModel> parentsOnly = Model.Catalog.GetBlueprints(BlueprintSearchFilter.BaseParents);
			foreach (IBlueprintModel blueprint in parentsOnly)
			{
				CreateEntryInternal(blueprint, true);
			}

			RefreshBlueprintList();
		}

		private void RefreshBlueprintList()
		{
			if (string.IsNullOrEmpty(Model.HierarchyBlueprintSearchValue))
			{
				foreach (EntryPresenter presenter in entryPresenterByBlueprint.Values)
				{
					presenter.SetVisible(true);
				}

				return;
			}

			foreach (EntryPresenter presenter in entryPresenterByBlueprint.Values)
			{
				presenter.SetVisible(false);
			}

			foreach (EntryPresenter presenter in entryPresenterByBlueprint.Values)
			{
				if (BlueprintMeetsFilter(Model.HierarchyBlueprintSearchValue, presenter.Model))
				{
					presenter.SetVisible(true);

					IBlueprintModel parent = presenter.Model.GetParent();
					while (parent != null)
					{
						entryPresenterByBlueprint[parent].SetVisible(true);
						parent = parent.GetParent();
					}
				}
			}
		}

		private void CreateEntryForNewBlueprint(IBlueprintModel blueprint)
		{
			if (blueprint.IsVariant)
			{
				return;
			}

			CreateEntryInternal(blueprint, false);
		}

		private void CreateEntryInternal(IBlueprintModel blueprint, bool withChildren)
		{
			blueprint.OnParentChanged.Register(BlueprintParentChanged);
			blueprint.OnNameChanged.Register(_ => { BlueprintNameChanged(blueprint); });

			IEntryView parentView = GetParentPresenter(blueprint)?.View;
			int entryIndex = GetBlueprintIndex(blueprint);

			IEntryView entryView = View.CreateEntryView(blueprint, entryIndex, parentView);
			var entry = new EntryPresenter(blueprint, entryView, Model);

			entryPresenterByBlueprint.Add(blueprint, entry);

			if (!withChildren)
			{
				return;
			}

			foreach (IBlueprintModel childBlueprint in blueprint.Children)
			{
				if (childBlueprint.IsVariant)
				{
					continue;
				}

				CreateEntryInternal(childBlueprint, true);
			}
		}

		private void RemoveEntry(IBlueprintModel blueprint)
		{
			if (blueprint.IsVariant)
			{
				return;
			}

			EntryPresenter presenter = entryPresenterByBlueprint[blueprint];
			View.DestroyEntryView(blueprint);

			presenter.Model.OnParentChanged.Unregister(BlueprintParentChanged);
			presenter.Dispose();

			entryPresenterByBlueprint.Remove(blueprint);
		}

		private static bool BlueprintMeetsFilter(string nameFilter, IBlueprintModel blueprint)
		{
			string capitalFilter = nameFilter.ToUpper();
			if (blueprint.Name.ToUpper().Contains(capitalFilter))
			{
				return true;
			}

			foreach (IBlueprintModel blueprintVariant in blueprint.Variants)
			{
				if (blueprintVariant.VariantId.StringValue.ToUpper().Contains(capitalFilter))
				{
					return true;
				}
			}

			return false;
		}

		private void ClearList()
		{
			foreach (EntryPresenter presenter in entryPresenterByBlueprint.Values.ToArray())
			{
				RemoveEntry(presenter.Model);
			}

			entryPresenterByBlueprint.Clear();
		}
#endregion
	}
}
