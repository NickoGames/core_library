using System;
using System.Collections.Generic;
using System.Reflection;
using Core.ECS.Editor.Inspector.Component;
using Core.ECS.Editor.Inspector.Component.Field;
using Core.Events;
using UnityEditor;
using UnityEngine.UIElements;

namespace Core.ECS.Editor.Component
{
	/// <inheritdoc cref="IComponentView"/>
	public class ComponentView : IComponentView, IDisposable
	{
		/// <inheritdoc />
		public IEvent<bool> OnFoldingChanged => onFoldingChanged;
		private readonly MultiRegisterEvent<bool> onFoldingChanged = new();

		/// <inheritdoc />
		public string Name
		{
			set { nameLabel.text = value; }
		}

		/// <inheritdoc />
		public bool IsUnfolded
		{
			get { return fieldFoldout.value; }
			set { fieldFoldout.SetValueWithoutNotify(value); }
		}

		/// <inheritdoc />
		public bool IsVisible
		{
			set { Root.style.display = new StyleEnum<DisplayStyle>(value ? DisplayStyle.Flex : DisplayStyle.None); }
		}

		/// <inheritdoc />
		public bool IsEditable
		{
			set { fieldGroupBox.SetEnabled(value); }
		}

		/// <inheritdoc />
		public bool IsFoldable
		{
			get { return fieldFoldout.visible; }
			set { fieldFoldout.visible = value; }
		}

		/// <inheritdoc />
		public VisualElement Root { get; }

		private readonly Foldout fieldFoldout;
		private readonly Label nameLabel;
		private readonly VisualElement foregroundElement;
		private readonly GroupBox fieldGroupBox;

		private readonly VisualTreeAsset fieldTemplate;
		private readonly Dictionary<FieldInfo, FieldView> fieldViewsByFieldInfo = new();

		public ComponentView(VisualElement root)
		{
			Root = root;

			fieldFoldout = Root.Q<Foldout>("FieldFoldout");

			nameLabel = Root.Q<Label>("NameLabel");

			foregroundElement = Root.Q<VisualElement>("Foreground");
			foregroundElement.RegisterCallback<ClickEvent>(ToggleFolding);

			fieldGroupBox = Root.Q<GroupBox>("FieldGroupBox");

			fieldTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
				"Assets/Scripts/Core.ECS.Editor/UXML/ComponentField.uxml");
		}

		/// <inheritdoc />
		public void Dispose()
		{
			foregroundElement.UnregisterCallback<ClickEvent>(ToggleFolding);

			foreach (FieldView fieldModel in fieldViewsByFieldInfo.Values)
			{
				fieldModel.Dispose();
			}
			fieldViewsByFieldInfo.Clear();
		}

		/// <inheritdoc />
		public IFieldView CreateFieldView(FieldInfo fieldInfo)
		{
			TemplateContainer viewRoot = fieldTemplate.CloneTree();
			var view = new FieldView(viewRoot);

			fieldViewsByFieldInfo.Add(fieldInfo, view);
			fieldGroupBox.Add(view.Root);

			return view;
		}

		private void ToggleFolding(ClickEvent evt)
		{
			if (evt.button == 0 &&
			    IsFoldable)
			{
				IsUnfolded = !fieldFoldout.value;
				onFoldingChanged.Invoke(IsUnfolded);
			}
		}
	}
}
