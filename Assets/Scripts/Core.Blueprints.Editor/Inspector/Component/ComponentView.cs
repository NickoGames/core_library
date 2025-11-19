using System;
using System.Collections.Generic;
using Core.Blueprints.Editor.Cache;
using Core.Blueprints.Editor.Inspector.Component.Field;
using Core.Blueprints.Editor.IntegrityTests.Tests;
using Core.Blueprints.Editor.Models;
using Core.Blueprints.Editor.Models.Editor;
using Core.Blueprints.Editor.TestPopup;
using Core.Events;
using Unity.Core.Editor.ClassRendering;
using Unity.Core.Editor.Popups;
using Unity.Core.Editor.Windows;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Core.Blueprints.Editor.Inspector.Component
{
	/// <inheritdoc cref="IComponentView"/>
	public class ComponentView : BaseView, IComponentView, IDisposable
	{
		/// <inheritdoc />
		public IEvent OnOpenContextMenu => onOpenContextMenu;
		private readonly MultiRegisterEvent onOpenContextMenu = new();

		/// <inheritdoc />
		public IEvent OnDelete => onDelete;
		private MultiRegisterEvent onDelete = new();

		/// <inheritdoc />
		public IEvent OnOpenTestPopup => onOpenTestPopup;
		private readonly MultiRegisterEvent onOpenTestPopup = new();

		/// <inheritdoc />
		public bool IsUnfolded
		{
			get => fieldFoldout.visible && fieldFoldout.value;
			set
			{
				if (!fieldFoldout.visible)
				{
					return;
				}

				fieldFoldout.value = value;
				foldingCache.IsUnfolded = value;
			}
		}

		/// <inheritdoc />
		public bool IsFoldable
		{
			get { return fieldFoldout.visible; }
			set { fieldFoldout.visible = value; }
		}

		/// <inheritdoc />
		public bool IsDeletable
		{
			get { return deleteButton.enabledSelf; }
			set { deleteButton.SetEnabled(value); }
		}

		/// <inheritdoc />
		public ComponentBackgroundColor BackgroundColor
		{
			set
			{
				headerBackgroundElement.ClearClassList();
				headerBackgroundElement.AddToClassList("component_header_" + value.ToString().ToLower());
			}
		}

		/// <inheritdoc />
		public bool IsVisible
		{
			set { Root.style.display = new StyleEnum<DisplayStyle>(value ? DisplayStyle.Flex : DisplayStyle.None); }
		}

		/// <inheritdoc />
		public TestState TestState
		{
			set
			{
				warningButton.EnableInClassList("warning_button_enabled", value == TestState.TestsFailed);
				warningButton.EnableInClassList("warning_button_disabled", value == TestState.NoTests);
				warningButton.EnableInClassList("warning_button_loading", value == TestState.TestsRunning);
				warningButton.EnableInClassList("warning_button_checkmark", value == TestState.TestsSucceed);
			}
		}

		private readonly RendererProvider rendererProvider;
		private readonly IFoldingCache foldingCache;

		private readonly Foldout fieldFoldout;
		private readonly Label componentName;
		private readonly VisualElement headerForegroundElement;
		private readonly VisualElement headerBackgroundElement;
		private readonly GroupBox fieldGroup;
		private readonly Button deleteButton;
		private readonly Button warningButton;

		private readonly Dictionary<IFieldModel, FieldView> fieldViewsByFieldModels = new();
		private readonly VisualTreeAsset fieldTemplate;

		public ComponentView(VisualElement root, RendererProvider rendererProvider, IFoldingCache foldingCache) : base(root)
		{
			this.rendererProvider = rendererProvider;
			this.foldingCache = foldingCache;

			fieldFoldout = Root.Q<Foldout>("FieldFoldout");

			componentName = Root.Q<Label>("ComponentName");
			componentName.RegisterCallback<ClickEvent>(ToggleComponentFolding);

			headerForegroundElement = Root.Q<VisualElement>("HeaderForegroundElement");
			headerForegroundElement.RegisterCallback<ContextClickEvent>(OpenContextMenu);

			headerBackgroundElement = Root.Q<VisualElement>("HeaderBackgroundElement");

			fieldGroup = fieldFoldout.Q<GroupBox>("FieldGroup");

			deleteButton = root.Q<Button>("DeleteButton");
			deleteButton.clicked += onDelete.Invoke;

			warningButton = root.Q<Button>("WarningButton");
			warningButton.clicked += onOpenTestPopup.Invoke;

			fieldTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
				"Assets/Scripts/Core.Blueprints.Editor/UXML/ComponentField.uxml");

			IsUnfolded = foldingCache.IsUnfolded;
		}

		/// <inheritdoc />
		public void Dispose()
		{
			componentName.RegisterCallback<ClickEvent>(ToggleComponentFolding);
			headerForegroundElement.RegisterCallback<ContextClickEvent>(OpenContextMenu);
			deleteButton.clicked -= onDelete.Invoke;
			warningButton.clicked -= onOpenTestPopup.Invoke;

			foreach (FieldView fieldView in fieldViewsByFieldModels.Values)
			{
				fieldView.Dispose();
			}
		}

		/// <inheritdoc />
		public void SetName(string name)
		{
			componentName.text = name;
		}

		/// <inheritdoc />
		public IFieldView CreateFieldView(IFieldModel field)
		{
			TemplateContainer template = fieldTemplate.CloneTree();
			IFoldingCache fieldFoldingCache = foldingCache.GetSubCache(field.FieldInfo.Name);
			var fieldView = new FieldView(template, rendererProvider, fieldFoldingCache);

			fieldGroup.Add(fieldView.Root);
			fieldViewsByFieldModels.Add(field, fieldView);

			return fieldView;
		}

		/// <inheritdoc />
		public void OpenTestPopup(IEnumerable<IBlueprintTestFailResult> failResults, Action<IDefaultPopup> popupOpened)
		{
			IntegrityTestPopup.Open(failResults, popupOpened);
		}

		private void ToggleComponentFolding(ClickEvent evt)
		{
			if (evt.button == 0)
			{
				IsUnfolded = !fieldFoldout.value;
			}
		}

		private void OpenContextMenu(ContextClickEvent evt)
		{
			onOpenContextMenu.Invoke();
		}
	}
}
