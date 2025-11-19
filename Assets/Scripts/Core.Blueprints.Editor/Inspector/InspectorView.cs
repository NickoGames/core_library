using System;
using System.Collections.Generic;
using System.Linq;
using Core.Blueprints.Editor.Cache;
using Core.Blueprints.Editor.Inspector.Component;
using Core.Blueprints.Editor.Models;
using Core.Events;
using Unity.Core.Editor.ClassRendering;
using Unity.Core.Editor.Windows;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Core.Blueprints.Editor.Inspector
{
	/// <inheritdoc cref="IInspectorView"/>
	public class InspectorView : BaseView, IInspectorView, IDisposable
	{
		/// <inheritdoc />
		public IEvent<string> OnComponentSearchValueChanged => onComponentSearchValueChanged;
		private readonly MultiRegisterEvent<string> onComponentSearchValueChanged = new();

		/// <inheritdoc />
		public IEvent OnCreateComponent => onCreateComponent;
		private readonly MultiRegisterEvent onCreateComponent = new();

		/// <inheritdoc />
		public IEvent<int> OnComponentCategoryChanged => onComponentCategoryChanged;
		private readonly MultiRegisterEvent<int> onComponentCategoryChanged = new();

		/// <inheritdoc />
		public IEvent<string> OnBlueprintNameChanged => onBlueprintNameChanged;
		private readonly MultiRegisterEvent<string> onBlueprintNameChanged = new();

		/// <inheritdoc />
		public IEvent OnDeleteBlueprint => onDeleteBlueprint;
		private readonly MultiRegisterEvent onDeleteBlueprint = new();

		/// <inheritdoc />
		public IEvent OnCreateVariant => onCreateVariant;
		private readonly MultiRegisterEvent onCreateVariant = new();

		/// <inheritdoc />
		public IEvent OnOpenVariantSelection => onOpenVariantSelection;
		private readonly MultiRegisterEvent onOpenVariantSelection =
			new();

		/// <inheritdoc />
		public IEvent OnDisplayPreviousVariant => onDisplayPreviousVariant;
		private readonly MultiRegisterEvent onDisplayPreviousVariant =
			new();

		/// <inheritdoc />
		public IEvent OnDisplayNextVariant => onDisplayNextVariant;
		private readonly MultiRegisterEvent onDisplayNextVariant =
			new();

		/// <inheritdoc />
		public IEvent<string> OnVariantIdChanged => onVariantIdChanged;
		private readonly MultiRegisterEvent<string> onVariantIdChanged = new();

		/// <inheritdoc />
		public string BlueprintName
		{
			set => blueprintNameTextField.SetValueWithoutNotify(value);
		}

		/// <inheritdoc />
		public string VariantId
		{
			set => variantNameTextField.SetValueWithoutNotify(value);
		}

		/// <inheritdoc />
		public bool Enabled
		{
			set
			{
				componentList.SetEnabled(value);
				componentSearchField.SetEnabled(value);
				BlueprintNameEditable = value;
				CreateComponentsEnabled = value;
				VariantIdEditable = value;
				SelectPreviousVariantEnabled = value;
				SelectNextVariantEnabled = value;
				createVariantButton.SetEnabled(value);
				deleteBlueprintButton.SetEnabled(value);
				componentCategoryDropdown.SetEnabled(value);
			}
		}

		/// <inheritdoc />
		public bool BlueprintNameEditable
		{
			set => blueprintNameTextField.SetEnabled(value);
		}

		/// <inheritdoc />
		public bool CreateComponentsEnabled
		{
			set => createComponentButton.SetEnabled(value);
		}

		/// <inheritdoc />
		public bool VariantIdEditable
		{
			set => variantNameTextField.SetEnabled(value);
		}

		/// <inheritdoc />
		public bool VariantSelectionEnabled
		{
			set => openVariantSelectionButton.SetEnabled(value);
		}

		/// <inheritdoc />
		public bool SelectPreviousVariantEnabled
		{
			set => selectPreviousVariantButton.SetEnabled(value);
		}

		/// <inheritdoc />
		public bool SelectNextVariantEnabled
		{
			set => selectNextVariantButton.SetEnabled(value);
		}

		/// <inheritdoc />
		public bool CreateVariantEnabled
		{
			set => createVariantButton.SetEnabled(value);
		}

		/// <inheritdoc />
		public string ComponentSearchValue
		{
			get => componentSearchField.value;
			set => componentSearchField.SetValueWithoutNotify(value);
		}

		private readonly RendererProvider rendererProvider;
		private readonly IFoldingCache foldingCache;

		private readonly ScrollView componentList;
		private readonly ToolbarPopupSearchField componentSearchField;
		private readonly TextField blueprintNameTextField;
		private readonly TextField variantNameTextField;

		private readonly Button openVariantSelectionButton;
		private readonly Button selectPreviousVariantButton;
		private readonly Button selectNextVariantButton;

		private readonly Button createVariantButton;

		private readonly Button createComponentButton;
		private readonly Button deleteBlueprintButton;

		private readonly DropdownField componentCategoryDropdown;

		private readonly Dictionary<IComponentModel, ComponentView> componentViewsByComponent
			= new();

		private readonly VisualTreeAsset componentTemplate;
		private string[] categories;

		public InspectorView(VisualElement root, RendererProvider rendererProvider, IFoldingCache foldingCache) : base(root)
		{
			this.rendererProvider = rendererProvider;
			this.foldingCache = foldingCache;
			componentList = Root.Q<ScrollView>("ComponentList");

			componentSearchField = Root.Q<ToolbarPopupSearchField>("ComponentSearchField");
			componentSearchField.RegisterValueChangedCallback(SearchValueChanged);

			blueprintNameTextField = Root.Q<TextField>("BlueprintNameTextField");
			blueprintNameTextField.RegisterCallback<FocusOutEvent>(BlueprintNameChanged);

			variantNameTextField = Root.Q<TextField>("VariantNameTextField");
			variantNameTextField.RegisterCallback<FocusOutEvent>(VariantIdChanged);

			createVariantButton = Root.Q<Button>("CreateVariantButton");
			createVariantButton.clicked += onCreateVariant.Invoke;

			openVariantSelectionButton = Root.Q<Button>("OpenVariantSelectionButton");
			openVariantSelectionButton.clicked += onOpenVariantSelection.Invoke;

			selectPreviousVariantButton = Root.Q<Button>("SelectPreviousVariantButton");
			selectPreviousVariantButton.clicked += onDisplayPreviousVariant.Invoke;

			selectNextVariantButton = Root.Q<Button>("SelectNextVariantButton");
			selectNextVariantButton.clicked += onDisplayNextVariant.Invoke;

			createComponentButton = Root.Q<Button>("CreateComponentButton");
			createComponentButton.clicked += onCreateComponent.Invoke;

			deleteBlueprintButton = Root.Q<Button>("DeleteBlueprintButton");
			deleteBlueprintButton.clicked += onDeleteBlueprint.Invoke;

			componentCategoryDropdown = Root.Q<DropdownField>("ComponentCategoryDropdown");
			componentCategoryDropdown.RegisterValueChangedCallback(ChangeComponentCategory);

			componentTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
				"Assets/Scripts/Core.Blueprints.Editor/UXML/InspectorComponent.uxml");
		}

		/// <inheritdoc />
		public void Dispose()
		{
			componentSearchField.UnregisterValueChangedCallback(SearchValueChanged);
			blueprintNameTextField.UnregisterCallback<FocusOutEvent>(BlueprintNameChanged);
			variantNameTextField.UnregisterCallback<FocusOutEvent>(VariantIdChanged);

			openVariantSelectionButton.clicked -= onOpenVariantSelection.Invoke;
			selectPreviousVariantButton.clicked -= onDisplayPreviousVariant.Invoke;
			selectNextVariantButton.clicked -= onDisplayNextVariant.Invoke;

			createVariantButton.clicked -= onOpenVariantSelection.Invoke;
			createComponentButton.clicked -= onCreateComponent.Invoke;
			deleteBlueprintButton.clicked -= onDeleteBlueprint.Invoke;

			componentCategoryDropdown.UnregisterValueChangedCallback(ChangeComponentCategory);

			foreach (ComponentView componentItemView in componentViewsByComponent.Values)
			{
				componentItemView.Dispose();
			}
		}

		/// <inheritdoc />
		public IComponentView CreateComponentView(IComponentModel component)
		{
			TemplateContainer template = componentTemplate.CloneTree();
			IFoldingCache componentFoldingCache = GetComponentFoldingCache(component);
			var itemView = new ComponentView(template, rendererProvider, componentFoldingCache);

			componentList.Add(template);
			componentViewsByComponent.Add(component, itemView);

			return itemView;
		}

		/// <inheritdoc />
		public void DestroyComponentView(IComponentModel component)
		{
			if (!componentViewsByComponent.ContainsKey(component))
			{
				return;
			}

			componentViewsByComponent[component].Dispose();
			componentList.Remove(componentViewsByComponent[component].Root);
			componentViewsByComponent.Remove(component);
		}

		/// <inheritdoc />
		public void SetComponentCategories(string[] categories, int selectedIndex)
		{
			this.categories = categories;
			componentCategoryDropdown.choices = categories.ToList();
			componentCategoryDropdown.SetValueWithoutNotify(categories[selectedIndex]);
		}

		private IFoldingCache GetComponentFoldingCache(IComponentModel component)
		{
			if (component.Owner.IsVariant)
			{
				return foldingCache.GetSubCache(component.Owner.ParentId.StringValue).GetSubCache(component.DefinitionType.Name);
			}

			return foldingCache.GetSubCache(component.Owner.Id.StringValue).GetSubCache(component.DefinitionType.Name);
		}

		private void SearchValueChanged(ChangeEvent<string> evt)
		{
			onComponentSearchValueChanged.Invoke(evt.newValue);
		}

		private void BlueprintNameChanged(FocusOutEvent evt)
		{
			onBlueprintNameChanged.Invoke(blueprintNameTextField.value);
		}

		private void VariantIdChanged(FocusOutEvent evt)
		{
			onVariantIdChanged.Invoke(variantNameTextField.value);
		}

		private void ChangeComponentCategory(ChangeEvent<string> evt)
		{
			for (int i = 0; i < categories.Length; i++)
			{
				if (categories[i] == evt.newValue)
				{
					onComponentCategoryChanged.Invoke(i);
					return;
				}
			}

			throw new ArgumentException($"The selected category {evt.newValue} is not set!");
		}
	}
}
