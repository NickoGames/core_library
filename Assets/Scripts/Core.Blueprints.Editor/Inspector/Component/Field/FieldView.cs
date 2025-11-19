using System;
using System.Collections.Generic;
using System.Reflection;
using Core.Blueprints.Editor.Cache;
using Core.Blueprints.Editor.IntegrityTests.Tests;
using Core.Blueprints.Editor.Models.Editor;
using Core.Blueprints.Editor.TestPopup;
using Core.Events;
using Unity.Core.Editor.ClassRendering;
using Unity.Core.Editor.ClassRendering.FieldRenderer;
using Unity.Core.Editor.ClassRendering.TypeRenderer;
using Unity.Core.Editor.Popups;
using Unity.Core.Editor.Windows;
using UnityEngine;
using UnityEngine.UIElements;

namespace Core.Blueprints.Editor.Inspector.Component.Field
{
	/// <inheritdoc cref="IFieldView"/>
	public class FieldView : BaseView, IFieldView, IDisposable
	{
		/// <inheritdoc />
		public IEvent OnFieldEdited => onFieldEdited;
		private readonly MultiRegisterEvent onFieldEdited = new();

		/// <inheritdoc />
		public IEvent OnResetClicked => onResetClicked;
		private readonly MultiRegisterEvent onResetClicked = new();

		/// <inheritdoc />
		public IEvent OnOpenContextMenu => onOpenContextMenu;
		private readonly MultiRegisterEvent onOpenContextMenu = new();

		/// <inheritdoc />
		public IEvent OnOpenTestPopup => onWarningClicked;
		private readonly MultiRegisterEvent onWarningClicked = new();

		/// <inheritdoc />
		public bool Resettable
		{
			set
			{
				resetButton.visible = value;
				resetButton.SetEnabled(value);

				var label = renderer?.FieldElement.Q<Label>();
				if (label != null)
				{
					label.style.unityFontStyleAndWeight = value
						                                      ? new StyleEnum<FontStyle>(FontStyle.Bold)
						                                      : new StyleEnum<FontStyle>(FontStyle.Normal);
				}
			}
		}

		/// <inheritdoc />
		public string Tooltip
		{
			set
			{
				if (renderer is null)
				{
					return;
				}

				SetTooltipRecursively(renderer.FieldElement, value);
			}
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

		private readonly Button resetButton;
		private readonly VisualElement fieldElement;
		private readonly Button warningButton;

		private BaseFieldRenderer renderer;

		public FieldView(
			VisualElement root,
			RendererProvider rendererProvider,
			IFoldingCache foldingCache) : base(root)
		{
			this.rendererProvider = rendererProvider;
			this.foldingCache = foldingCache;

			resetButton = Root.Q<Button>("ResetButton");
			resetButton.clicked += onResetClicked.Invoke;

			fieldElement = Root.Q<VisualElement>("FieldElement");

			warningButton = Root.Q<Button>("WarningButton");
			warningButton.clicked += onWarningClicked.Invoke;
		}

		/// <inheritdoc />
		public void Dispose()
		{
			resetButton.clicked -= onResetClicked.Invoke;
			warningButton.clicked -= onWarningClicked.Invoke;

			renderer.OnFieldEdited?.Unregister(onFieldEdited.Invoke);
			renderer.FieldElement?.UnregisterCallback<ContextClickEvent>(ContextClicked);

			switch (renderer)
			{
				case IFoldableRenderer foldableRenderer:
					foldableRenderer.OnFoldingCached.Unregister(RenderFoldingChanged);
					break;

				case SimpleFieldRenderer { TypeRenderer: IFoldableRenderer foldableSubRenderer }:
					foldableSubRenderer.OnFoldingCached.Unregister(RenderFoldingChanged);
					break;
			}
		}

		/// <inheritdoc />
		public void InitializeRenderer(
			FieldInfo field,
			IComponentDefinition targetComponent,
			IComponentDefinition sourceComponent)
		{
			if (rendererProvider.TryCreateFieldRenderer(
				    field,
				    targetComponent,
				    sourceComponent,
				    out renderer))
			{
				renderer.OnFieldEdited.Register(onFieldEdited.Invoke);
				renderer.FieldElement.RegisterCallback<ContextClickEvent>(ContextClicked);

				// TODO: fix renderer so this is not necessary anymore!
				switch (renderer)
				{
					case IFoldableRenderer foldableRenderer:
						foldableRenderer.OnFoldingCached.Register(RenderFoldingChanged);
						foldableRenderer.SetFolding(foldingCache.IsUnfolded);
						break;

					case SimpleFieldRenderer { TypeRenderer: IFoldableRenderer foldableSubRenderer }:
						foldableSubRenderer.OnFoldingCached.Register(RenderFoldingChanged);
						foldableSubRenderer.SetFolding(foldingCache.IsUnfolded);
						break;
				}

				fieldElement.Add(renderer.FieldElement);
			}
			else
			{
				throw new ArgumentException($"No renderer found for type {field.FieldType}.");
			}
		}

		/// <inheritdoc />
		public void SetRendererSource(IComponentDefinition sourceComponent)
		{
			renderer.SetSourceObject(sourceComponent);
			renderer.UpdateVisuals();
		}

		/// <inheritdoc />
		public void OpenTestPopup(
			IEnumerable<IBlueprintTestFailResult> failResults,
			Action<IDefaultPopup> onPopupOpened)
		{
			IntegrityTestPopup.Open(failResults, onPopupOpened);
		}

		private void ContextClicked(ContextClickEvent evt)
		{
			onOpenContextMenu.Invoke();
		}

		private void SetTooltipRecursively(VisualElement parent, string tooltip)
		{
			parent.tooltip = tooltip;
			foreach (VisualElement child in parent.Children())
			{
				SetTooltipRecursively(child, tooltip);
			}
		}

		private void RenderFoldingChanged(bool isFolded)
		{
			foldingCache.IsUnfolded = isFolded;
		}
	}
}
