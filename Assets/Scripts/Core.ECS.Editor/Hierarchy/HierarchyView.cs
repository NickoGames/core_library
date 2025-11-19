using System;
using System.Collections.Generic;
using Core.Events;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Core.ECS.Editor.Hierarchy
{
	/// <inheritdoc cref="IHierarchyView"/>
	public class HierarchyView : IHierarchyView, IDisposable
	{
		/// <inheritdoc />
		public IEvent OnCreateEntity => onOnCreateEntity;
		private readonly MultiRegisterEvent onOnCreateEntity = new();

		/// <inheritdoc />
		public IEvent<string> OnSearchValueChanged => onSearchValueChanged;
		private readonly MultiRegisterEvent<string> onSearchValueChanged = new();

		/// <inheritdoc />
		public string SearchValue { get; private set; }

		/// <inheritdoc />
		public VisualElement Root { get; }

		/// <inheritdoc />
		public bool SetCreateEntityButtonEnabled
		{
			set { createEntityButton.SetEnabled(value); }
		}

		private readonly VisualElement entryScrollView;
		private readonly Button createEntityButton;
		private readonly ToolbarSearchField entitySearchField;

		private readonly VisualTreeAsset entryTemplate;
		private readonly Dictionary<EntityId, EntryView> entryViewsByEntityId = new();

		public HierarchyView(VisualElement root)
		{
			this.Root = root;

			entryScrollView = Root.Q<VisualElement>("EntryScrollView");

			createEntityButton = Root.Q<Button>("CreateEntityButton");
			createEntityButton.clicked += onOnCreateEntity.Invoke;

			entitySearchField = Root.Q<ToolbarSearchField>("EntitySearchField");
			entitySearchField.RegisterValueChangedCallback(SearchValueChanged);

			entryTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
				"Assets/Scripts/Core.ECS.Editor/UXML/HierarchyEntry.uxml");
		}

		/// <inheritdoc />
		public void Dispose()
		{
			createEntityButton.clicked -= onOnCreateEntity.Invoke;
			entitySearchField.UnregisterValueChangedCallback(SearchValueChanged);

			ClearEntries();
		}

		/// <inheritdoc />
		public IEntryView CreateEntry(EntityId entityId)
		{
			TemplateContainer entryRoot = entryTemplate.CloneTree();
			var view = new EntryView(entryRoot);

			entryScrollView.Add(view.Root);
			entryViewsByEntityId.Add(entityId, view);

			return view;
		}

		/// <inheritdoc />
		public void DeleteEntry(EntityId entityId)
		{
			EntryView view = entryViewsByEntityId[entityId];

			view.Dispose();
			entryScrollView.Remove(view.Root);

			entryViewsByEntityId.Remove(entityId);
		}

		/// <inheritdoc />
		public void ClearEntries()
		{
			foreach (EntryView entryView in entryViewsByEntityId.Values)
			{
				entryScrollView.Remove(entryView.Root);
				entryView.Dispose();
			}

			entryViewsByEntityId.Clear();
		}

		private void SearchValueChanged(ChangeEvent<string> evt)
		{
			SearchValue = evt.newValue;
			onSearchValueChanged.Invoke(evt.newValue);
		}
	}
}
