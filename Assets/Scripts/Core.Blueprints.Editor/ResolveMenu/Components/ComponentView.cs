using System;
using System.Collections.Generic;
using Core.Blueprints.Editor.ResolveMenu.Components.Field;
using Core.Blueprints.Editor.Serialization;
using Unity.Core.Editor.Windows;
using UnityEditor;
using UnityEngine.UIElements;

namespace Core.Blueprints.Editor.ResolveMenu.Components
{
	/// <inheritdoc cref="IComponentView"/>>
	public class ComponentView : BaseView, IComponentView, IDisposable
	{
		/// <inheritdoc />
		public IResolveOptionsView<ComponentResolvingMethod, Type> ResolveOptionsView => resolveOptionsView;
		private readonly ResolveOptionsView<ComponentResolvingMethod, Type> resolveOptionsView;

		/// <inheritdoc />
		public bool CanResolveComponent
		{
			set =>
				resolveComponentPanel.style.display =
					new StyleEnum<DisplayStyle>(value ? DisplayStyle.Flex : DisplayStyle.None);
		}

		/// <inheritdoc />
		public string Name
		{
			set => componentFoldout.text = value;
		}

		/// <inheritdoc />
		public string ResolveComponentInfo
		{
			set => resolveComponentInfoButton.tooltip = value;
		}

		/// <inheritdoc />
		public string ResolveFieldInfo
		{
			set => resolveFieldInfoButton.tooltip = value;
		}

		private readonly Dictionary<IInvalidFieldView, InvalidFieldView> fieldViewsByInterface = new();

		private readonly VisualTreeAsset fieldTemplate;

		private readonly Foldout componentFoldout;
		private readonly Button resolveComponentInfoButton;
		private readonly Button resolveFieldInfoButton;
		private readonly VisualElement resolveComponentPanel;
		private readonly VisualElement resolveFieldsPanel;
		private readonly ScrollView fieldScrollView;

		/// <inheritdoc />
		public ComponentView(VisualElement root) : base(root)
		{
			componentFoldout = Root.Q<Foldout>("ComponentFoldout");

			resolveComponentInfoButton = Root.Q<Button>("ResolveComponentInfoButton");
			resolveFieldInfoButton = Root.Q<Button>("ResolveFieldInfoButton");

			resolveComponentPanel = Root.Q<VisualElement>("ResolveComponentPanel");
			resolveFieldsPanel = Root.Q<VisualElement>("ResolveFieldsPanel");
			resolveFieldsPanel.style.display = new StyleEnum<DisplayStyle>(DisplayStyle.None);

			fieldScrollView = Root.Q<ScrollView>("FieldScrollView");

			resolveOptionsView =
				new ResolveOptionsView<ComponentResolvingMethod, Type>(
					Root.Q<VisualElement>("ResolveOptions"),
					ComponentResolvingMethod.Delete,
					type => type != null ? type.Name : string.Empty);

			fieldTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
				"Assets/Scripts/Core.Blueprints.Editor/UXML/ResolveMenu/Field.uxml");
		}

		/// <inheritdoc />
		public void Dispose()
		{
			resolveOptionsView.Dispose();

			foreach (InvalidFieldView fieldView in fieldViewsByInterface.Values)
			{
				fieldView.Dispose();
			}
		}

		/// <inheritdoc />
		public IInvalidFieldView CreateFieldView()
		{
			TemplateContainer template = fieldTemplate.CloneTree();
			var componentView = new InvalidFieldView(template);

			fieldScrollView.Add(componentView.Root);
			fieldViewsByInterface.Add(componentView, componentView);

			resolveFieldsPanel.style.display = new StyleEnum<DisplayStyle>(DisplayStyle.Flex);

			return componentView;
		}

		/// <inheritdoc />
		public void DestroyFieldView(IInvalidFieldView view)
		{
			fieldScrollView.Remove(fieldViewsByInterface[view].Root);
			fieldViewsByInterface[view].Dispose();
			fieldViewsByInterface.Remove(view);
		}
	}
}
