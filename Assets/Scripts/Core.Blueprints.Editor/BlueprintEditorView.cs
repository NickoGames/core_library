using System;
using System.Collections.Generic;
using Core.Blueprints.Editor.Cache;
using Core.Blueprints.Editor.Inspector;
using Core.Blueprints.Editor.Hierarchy;
using Core.Blueprints.Editor.IntegrityTests.Tests;
using Core.Blueprints.Editor.ResolveMenu;
using Core.Blueprints.Editor.TestPopup;
using Core.Events;
using Unity.Core.Editor.ClassRendering;
using Unity.Core.Editor.Popups;
using Unity.Core.Editor.Windows;
using UnityEngine;
using UnityEngine.UIElements;

namespace Core.Blueprints.Editor
{
	/// <summary>
	/// View of the <see cref="BlueprintEditor{TEditorModel}"/>.
	/// </summary>
	public class BlueprintEditorView : BaseView, IBlueprintEditorView
	{
		/// <inheritdoc />
		public IEvent OnReload => onReload;
		private readonly MultiRegisterEvent onReload = new();

		/// <inheritdoc />
		public IEvent OnRunTests => onRunTests;
		private readonly MultiRegisterEvent onRunTests = new();

		/// <inheritdoc />
		public IEvent<KeyCode, bool> OnKeyPressed => onKeyPressed;
		private readonly MultiRegisterEvent<KeyCode, bool> onKeyPressed = new();

		/// <inheritdoc />
		public IEvent OnOpenTestPopup => onOpenTestPopup;
		private readonly MultiRegisterEvent onOpenTestPopup = new();

		/// <inheritdoc />
		public IHierarchyView HierarchyView => hierarchyView;
		private readonly HierarchyView hierarchyView;

		/// <inheritdoc />
		public IInspectorView InspectorView => inspectorView;
		private readonly InspectorView inspectorView;

		/// <inheritdoc />
		public IResolveMenuView ResolveMenuView => resolveMenuView;
		private readonly ResolveMenuView resolveMenuView;

		/// <inheritdoc />
		public string TestCaption
		{
			set => testProgressCaption.text = value;
		}

		/// <inheritdoc />
		public float TestProgress
		{
			set
			{
				testProgressBar.value = value;
				testProgressBar.title = (value * 100).ToString("0.##\\%");
			}
		}

		/// <inheritdoc />
		public int FailedTests
		{
			set => failedTestAmountLabel.text = value.ToString();
		}

		private readonly RendererProvider rendererProvider;
		private readonly FoldingCache foldingCache;

		private readonly Button runTestsButton;
		private readonly Button reloadButton;
		private readonly Button warningButton;

		private readonly Label testProgressCaption;
		private readonly ProgressBar testProgressBar;
		private readonly Label failedTestAmountLabel;

		public BlueprintEditorView(VisualElement root, RendererProvider rendererProvider) : base(root)
		{
			this.rendererProvider = rendererProvider;
			foldingCache = new FoldingCache();

			Root.RegisterCallback<KeyDownEvent>(KeyPressed);
			Root.Focus();

			reloadButton = Root.Q<Button>("ReloadButton");
			runTestsButton = root.Q<Button>("RunTestsButton");
			runTestsButton.clicked += onRunTests.Invoke;

			reloadButton = root.Q<Button>("ReloadButton");
			reloadButton.clicked += onReload.Invoke;

			warningButton = root.Q<Button>("WarningButton");
			warningButton.clicked += onOpenTestPopup.Invoke;

			testProgressCaption = root.Q<Label>("TestProgressCaption");
			testProgressBar = root.Q<ProgressBar>("TestProgressBar");
			failedTestAmountLabel = root.Q<Label>("FailedTestAmountLabel");

			hierarchyView = CreateHierarchyView();
			inspectorView = CreateInspectorRoot();
			resolveMenuView = CreateResolveMenuView();
		}

		/// <inheritdoc />
		public void Dispose()
		{
			Root.UnregisterCallback<KeyDownEvent>(KeyPressed);

			runTestsButton.clicked -= onRunTests.Invoke;
			reloadButton.clicked -= onReload.Invoke;
			warningButton.clicked -= onOpenTestPopup.Invoke;

			hierarchyView.Dispose();
			inspectorView.Dispose();
		}

		/// <inheritdoc />
		public void OpenTestPopup(
			IEnumerable<IBlueprintTestFailResult> failResults,
			Action<IDefaultPopup> onPopupOpened)
		{
			IntegrityTestPopup.Open(failResults, onPopupOpened);
		}

		private void KeyPressed(KeyDownEvent evt)
		{
			onKeyPressed.Invoke(evt.keyCode, evt.shiftKey);
		}

		private HierarchyView CreateHierarchyView()
		{
			var hierarchyRoot = Root.Q<VisualElement>("Hierarchy");
			return new HierarchyView(hierarchyRoot, foldingCache);
		}

		private InspectorView CreateInspectorRoot()
		{
			var inspectorRoot = Root.Q<VisualElement>("Inspector");
			return new InspectorView(inspectorRoot, rendererProvider, foldingCache);
		}

		private ResolveMenuView CreateResolveMenuView()
		{
			var resolveMenuRoot = Root.Q<VisualElement>("ResolveMenu");
			return new ResolveMenuView(resolveMenuRoot);
		}
	}
}
