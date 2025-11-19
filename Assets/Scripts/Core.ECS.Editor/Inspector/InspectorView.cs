using System;
using System.Collections.Generic;
using Core.ECS.Editor.Component;
using Core.ECS.Editor.Inspector.Component;
using Core.Events;
using Unity.Core.Editor.ClassRendering;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Core.ECS.Editor.Inspector
{
	/// <inheritdoc cref="IInspectorView"/>
	public class InspectorView : IInspectorView, IDisposable
	{
		/// <inheritdoc />
		public IEvent<string> OnSearchValueChanged => onSearchValueChanged;
		private readonly MultiRegisterEvent<string> onSearchValueChanged = new();

		/// <inheritdoc />
		public IEvent OnOpenBlueprintEditor => onOpenBlueprintEditor;
		private readonly MultiRegisterEvent onOpenBlueprintEditor = new();

		/// <inheritdoc />
		public IEvent OnDelete => onDelete;
		private readonly MultiRegisterEvent onDelete = new();

		/// <inheritdoc />
		public string Name
		{
			set { entityNameLabel.text = value; }
		}

		/// <inheritdoc />
		public string SearchValue { get; private set; }

		/// <inheritdoc />
		public VisualElement BlueprintRendererElement
		{
			set
			{
				blueprintSelectionElement.Clear();

				if (value != null)
				{
					blueprintSelectionElement.Add(value);
				}
			}
		}

		/// <inheritdoc />
		public bool SetBlueprintSelectionEnabled
		{
			set
			{
				blueprintSelectionElement?.SetEnabled(value);
				openBlueprintEditorButton?.SetEnabled(value);
			}
		}

		/// <inheritdoc />
		public bool SetDeleteEntityEnabled
		{
			set { deleteButton.SetEnabled(value); }
		}

		/// <inheritdoc />
		public VisualElement Root { get; }

		private readonly Label entityNameLabel;
		private readonly ScrollView componentScrollView;
		private readonly VisualElement blueprintSelectionElement;
		private readonly Button openBlueprintEditorButton;
		private readonly ToolbarSearchField componentSearchField;
		private readonly Button deleteButton;

		private readonly Dictionary<Type, ComponentView> componentViewsByType = new();
		private readonly VisualTreeAsset componentTemplate;

		public InspectorView(VisualElement root)
		{
			this.Root = root;

			entityNameLabel = Root.Q<Label>("EntityNameLabel");
			componentScrollView = Root.Q<ScrollView>("ComponentScrollView");
			blueprintSelectionElement = Root.Q<VisualElement>("BlueprintSelectionElement");

			openBlueprintEditorButton = Root.Q<Button>("OpenBlueprintEditorButton");
			openBlueprintEditorButton.clicked += onOpenBlueprintEditor.Invoke;

			componentSearchField = Root.Q<ToolbarSearchField>("ComponentSearchField");
			componentSearchField.RegisterValueChangedCallback(SearchValueChanged);

			deleteButton = Root.Q<Button>("DeleteButton");
			deleteButton.clicked += onDelete.Invoke;

			componentTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
				"Assets/Scripts/Core.ECS.Editor/UXML/InspectorComponent.uxml");
		}

		/// <inheritdoc />
		public void Dispose()
		{
			ClearComponents();
			componentSearchField.UnregisterValueChangedCallback(SearchValueChanged);
			openBlueprintEditorButton.clicked -= onOpenBlueprintEditor.Invoke;
			deleteButton.clicked -= onDelete.Invoke;
		}

		/// <inheritdoc />
		public IComponentView CreateComponentView(Type type)
		{
			TemplateContainer viewRoot = componentTemplate.CloneTree();
			var view = new ComponentView(viewRoot);

			componentScrollView.Add(view.Root);
			componentViewsByType.Add(type, view);

			return view;
		}

		/// <inheritdoc />
		public void ClearComponents()
		{
			foreach (ComponentView componentView in componentViewsByType.Values)
			{
				componentView.Dispose();
				componentScrollView.Remove(componentView.Root);
			}

			componentViewsByType.Clear();
		}

		private void SearchValueChanged(ChangeEvent<string> evt)
		{
			SearchValue = evt.newValue;
			onSearchValueChanged.Invoke(evt.newValue);
		}
	}
}
