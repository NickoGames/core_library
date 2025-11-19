using System;
using System.Collections.Generic;
using System.Linq;
using Core.Blueprints.Editor.Cache;
using Core.Blueprints.Editor.Hierarchy.Entry;
using Core.Blueprints.Editor.Models;
using Core.Events;
using Unity.Core.Editor.Windows;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Core.Blueprints.Editor.Hierarchy
{
	/// <inheritdoc cref="IHierarchyView"/>
	public class HierarchyView : BaseView, IHierarchyView, IDisposable
	{
		/// <inheritdoc />
		public IEvent OnCreateBlueprint => onCreateBlueprint;
		private readonly MultiRegisterEvent onCreateBlueprint = new();

		/// <inheritdoc />
		public IEvent<string> OnBlueprintSearchValueChanged => onBlueprintSearchValueChanged;
		private readonly MultiRegisterEvent<string> onBlueprintSearchValueChanged = new();

		/// <inheritdoc />
		public IEvent OnUnselectBlueprint => onUnselectBlueprint;

		/// <inheritdoc />
		public string BlueprintSearchValue
		{
			set => blueprintSearchField.SetValueWithoutNotify(value);
		}

		private readonly IFoldingCache foldingCache;

		private readonly MultiRegisterEvent onUnselectBlueprint = new();

		private readonly ScrollView blueprintList;
		private readonly ToolbarPopupSearchField blueprintSearchField;
		private readonly Button createBlueprintButton;

		private readonly VisualTreeAsset entryTemplate;

		private readonly Dictionary<IBlueprintModel, EntryView> entryViewsByBlueprintIds
			= new();
		private readonly Dictionary<VisualElement, EntryView> entryViewsByRoot
			= new();

		public HierarchyView(VisualElement root, IFoldingCache foldingCache) : base(root)
		{
			this.foldingCache = foldingCache;
			blueprintList = Root.Q<ScrollView>("BlueprintList");
			blueprintList.RegisterCallback<PointerUpEvent>(UnselectBlueprint);

			blueprintSearchField = Root.Q<ToolbarPopupSearchField>("BlueprintSearchField");
			blueprintSearchField.RegisterValueChangedCallback(SearchValueChanged);

			createBlueprintButton = Root.Q<Button>("CreateBlueprintButton");
			createBlueprintButton.clicked += onCreateBlueprint.Invoke;

			entryTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
				"Assets/Scripts/Core.Blueprints.Editor/UXML/HierarchyEntry.uxml");
		}

		/// <inheritdoc />
		public void Dispose()
		{
			blueprintList.UnregisterCallback<PointerUpEvent>(UnselectBlueprint);
			blueprintSearchField.UnregisterValueChangedCallback(SearchValueChanged);
			createBlueprintButton.clicked -= onCreateBlueprint.Invoke;

			foreach (EntryView view in entryViewsByBlueprintIds.Values)
			{
				view.Dispose();
			}

			entryViewsByBlueprintIds.Clear();
			entryViewsByRoot.Clear();
		}

		/// <inheritdoc />
		public IEntryView CreateEntryView(
			IBlueprintModel blueprint,
			int index,
			IEntryView parentView = null)
		{
			if (entryViewsByBlueprintIds.ContainsKey(blueprint))
			{
				throw new ArgumentException(
					$"{nameof(HierarchyView)} already created and {nameof(IEntryView)} for blueprint with id {blueprint}.");
			}

			TemplateContainer entryRoot = entryTemplate.CloneTree();
			IFoldingCache entryFoldingCache = foldingCache.GetSubCache(blueprint.Id.StringValue);
			var view = new EntryView(entryRoot, entryFoldingCache);
			
			view.Foldable = false;

			VisualElement viewRoot = parentView == null ? blueprintList : parentView.ChildRoot;
			AddOrInsert(view.Root, viewRoot, index);

			if (parentView != null)
			{
				parentView.Foldable = true;
				view.IsChild = true;
			}

			entryViewsByBlueprintIds.Add(blueprint, view);
			entryViewsByRoot.Add(view.Root, view);
			return view;
		}

		/// <inheritdoc />
		public void SetEntryViewIndex(IBlueprintModel blueprint, int index)
		{
			EntryView view = entryViewsByBlueprintIds[blueprint];
			view.Root.parent.Insert(index, view.Root);
		}

		/// <inheritdoc />
		public void DestroyEntryView(IBlueprintModel blueprint)
		{
			if (!entryViewsByBlueprintIds.ContainsKey(blueprint))
			{
				return;
			}

			EntryView view = entryViewsByBlueprintIds[blueprint];
			TryGetParentView(view, out EntryView currentParentView);

			view.Root.parent.Remove(view.Root);
			view.Dispose();

			entryViewsByBlueprintIds.Remove(blueprint);
			entryViewsByRoot.Remove(view.Root);

			if (currentParentView != null && currentParentView.ChildRoot.childCount == 0)
			{
				currentParentView.Foldable = false;
			}
		}

		/// <inheritdoc />
		public void SetEntryParent(IBlueprintModel blueprint, IBlueprintModel parent, int index)
		{
			EntryView view = entryViewsByBlueprintIds[blueprint];
			TryGetParentView(view, out EntryView currentParentView);

			VisualElement newParent;
			if (parent is null)
			{
				newParent = blueprintList.contentContainer;
				view.IsChild = false;
			}
			else
			{
				newParent = entryViewsByBlueprintIds[parent].ChildRoot;
				entryViewsByBlueprintIds[parent].Foldable = true;
				view.IsChild = true;
			}

			AddOrInsert(view.Root, newParent, index);

			if (currentParentView != null && currentParentView.ChildRoot.childCount == 0)
			{
				currentParentView.Foldable = false;
			}
		}

		/// <inheritdoc />
		public bool TryGetViewAbove(IEntryView view, out IEntryView viewAbove)
		{
			VisualElement parentRoot = view.Root.parent;
			entryViewsByRoot.TryGetValue(parentRoot.parent.parent, out EntryView parentView);

			if (parentView != null && !parentView.IsUnfolded)
			{
				viewAbove = parentView;
				return true;
			}

			int indexInParent = parentRoot.IndexOf(view.Root);
			if (indexInParent > 0)
			{
				VisualElement aboveRoot = parentRoot.Children().ToArray()[indexInParent - 1];
				EntryView aboveView = entryViewsByRoot[aboveRoot];

				viewAbove = GetLowestViewIn(aboveView);
				return true;
			}

			viewAbove = parentView;
			return parentView != null;
		}

		/// <inheritdoc />
		public bool TryGetViewBelow(IEntryView view, out IEntryView viewBelow)
		{
			if (view.IsUnfolded && view.ChildRoot.childCount > 0)
			{
				VisualElement firstChildRoot = view.ChildRoot.Children().First();
				viewBelow = entryViewsByRoot[firstChildRoot];
				return true;
			}

			VisualElement parentRoot = view.Root.parent;
			int indexInParent = parentRoot.IndexOf(view.Root);

			entryViewsByRoot.TryGetValue(parentRoot.parent.parent, out EntryView parentView);

			if ((parentView != null && !parentView.IsUnfolded) || indexInParent == parentRoot.childCount - 1)
			{
				viewBelow = GetViewBelowParent(view);
				return viewBelow != null;
			}

			VisualElement belowRoot = parentRoot.Children().ToArray()[indexInParent + 1];
			viewBelow = entryViewsByRoot[belowRoot];
			return true;
		}

		private EntryView GetLowestViewIn(EntryView parentView)
		{
			if (!parentView.IsUnfolded || parentView.ChildRoot.childCount == 0)
			{
				return parentView;
			}

			VisualElement lowestChildRoot = parentView.ChildRoot.Children().Last();
			EntryView lowestChildView = entryViewsByRoot[lowestChildRoot];
			return GetLowestViewIn(lowestChildView);
		}

		private IEntryView GetViewBelowParent(IEntryView view)
		{
			if (view.Root.parent == blueprintList)
			{
				return null;
			}

			VisualElement parentRoot = view.Root.parent.parent.parent;
			int parentRootIndex = parentRoot.parent.IndexOf(parentRoot);

			if (parentRootIndex < parentRoot.parent.childCount - 1)
			{
				VisualElement nextRoot = parentRoot.parent.Children().ToArray()[parentRootIndex + 1];
				return entryViewsByRoot[nextRoot];
			}

			return GetViewBelowParent(entryViewsByRoot[parentRoot]);
		}

		private void AddOrInsert(VisualElement child, VisualElement parent, int index)
		{
			if (index >= parent.childCount)
			{
				parent.Add(child);
			}
			else
			{
				parent.Insert(index, child);
			}
		}

		private void TryGetParentView(EntryView childView, out EntryView parentView)
		{
			foreach (EntryView view in entryViewsByBlueprintIds.Values)
			{
				if (view.ChildRoot == childView.Root.parent)
				{
					parentView = view;
				}
			}

			parentView = null;
		}

		private void UnselectBlueprint(PointerUpEvent evt)
		{
			if (evt.button == 0)
			{
				onUnselectBlueprint.Invoke();
			}
		}

		private void SearchValueChanged(ChangeEvent<string> evt)
		{
			onBlueprintSearchValueChanged.Invoke(evt.newValue);
		}
	}
}
