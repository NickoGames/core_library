using System;
using System.Collections.Generic;
using Core.Blueprints.Editor.ResolveMenu.Components;
using Core.Events;
using Unity.Core.Editor.Windows;
using UnityEditor;
using UnityEngine.UIElements;

namespace Core.Blueprints.Editor.ResolveMenu
{
	/// <inheritdoc cref="IResolveMenuView"/>>
	public class ResolveMenuView : BaseView, IResolveMenuView, IDisposable
	{
		/// <inheritdoc />
		public IEvent OnApplyResolve => onApplyResolve;
		private readonly MultiRegisterEvent onApplyResolve = new();

		/// <inheritdoc />
		public bool IsOpen
		{
			set => Root.style.display = new StyleEnum<DisplayStyle>(value ? DisplayStyle.Flex : DisplayStyle.None);
		}

		/// <inheritdoc />
		public string InfoCaption
		{
			set => infoCaptionLabel.text = value;
		}

		private readonly Dictionary<IComponentView, ComponentView> componentViewsByInterface = new();

		private readonly VisualTreeAsset componentTemplate;

		private readonly Label infoCaptionLabel;
		private readonly ScrollView componentScrollView;
		private readonly Button resolveButton;

		/// <inheritdoc />
		public ResolveMenuView(VisualElement root) : base(root)
		{
			infoCaptionLabel = Root.Q<Label>("InfoCaptionLabel");

			componentScrollView = Root.Q<ScrollView>("ComponentScrollView");

			resolveButton = Root.Q<Button>("ResolveButton");
			resolveButton.clicked += onApplyResolve.Invoke;

			componentTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
				"Assets/Scripts/Core.Blueprints.Editor/UXML/ResolveMenu/Component.uxml");
		}

		/// <inheritdoc />
		public void Dispose()
		{
			resolveButton.clicked -= onApplyResolve.Invoke;
			ClearComponentList();
		}

		/// <inheritdoc />
		public IComponentView CreateComponentView()
		{
			TemplateContainer template = componentTemplate.CloneTree();
			var componentView = new ComponentView(template);

			componentScrollView.Add(componentView.Root);
			componentViewsByInterface.Add(componentView, componentView);

			return componentView;
		}

		/// <inheritdoc />
		public void DestroyComponentView(IComponentView view)
		{
			componentScrollView.Remove(componentViewsByInterface[view].Root);
			componentViewsByInterface[view].Dispose();
			componentViewsByInterface.Remove(view);
		}

		private void ClearComponentList()
		{
			foreach (ComponentView componentView in componentViewsByInterface.Values)
			{
				componentView.Dispose();
			}
		}
	}
}
