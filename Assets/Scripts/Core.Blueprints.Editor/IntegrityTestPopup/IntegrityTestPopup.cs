using System;
using System.Collections.Generic;
using Core.Blueprints.Editor.IntegrityTests.Tests;
using Core.Blueprints.Editor.Models;
using Core.Blueprints.Editor.TestPopup.Models;
using Core.Dependency;
using Unity.Core.Editor.Popups;
using UnityEditor;
using UnityEngine.UIElements;

namespace Core.Blueprints.Editor.TestPopup
{
	/// <summary>
	/// Popup which displays information about integrity tests that were run for certain <see cref="IBlueprintModel"/>s.<br/>
	/// This popup will provide buttons to run fixes for the given tests in case fixes were provided by the test.<br/>
	/// </summary>
	/// <remarks>
	/// The popup will close automatically in case it loses focus.
	/// </remarks>
	public static class IntegrityTestPopup
	{
		private const string VisualTreeAssetPath =
			"Assets/Scripts/Core.Blueprints.Editor/UXML/IntegrityTestPopup/TestPopup.uxml";

		private static IntegrityTestPopupEditor editorInstance;
		private static DependencyContainer dependencyContainer;

		private static IDefaultPopup popupInstance;
		private static Action<IDefaultPopup> onPopupOpenedCallback;

		/// <summary>
		/// Opens the popup with information about the <see cref="IBlueprintModel"/> and its <see cref="IBlueprintModel.FailResults"/>s.
		/// </summary>
		/// <param name="failResult">The report to show in the popup.</param>
		/// <param name="onPopupOpened">Will be called when the popup was opened.</param>
		public static void Open(
			IBlueprintTestFailResult failResult,
			Action<IDefaultPopup> onPopupOpened)
		{
			Open(new[] { failResult }, onPopupOpened);
		}

		/// <summary>
		/// Opens the popup with information about multiple <see cref="IBlueprintModel"/> and their <see cref="IBlueprintModel.FailResults"/>s.
		/// </summary>
		/// <param name="failResults">The reports to show in the popup.</param>
		/// <param name="onPopupOpened">Will be called when the popup was opened.</param>
		public static void Open(
			IEnumerable<IBlueprintTestFailResult> failResults,
			Action<IDefaultPopup> onPopupOpened)
		{
			dependencyContainer = new DependencyContainer();
			dependencyContainer.Bind<IEnumerable<IBlueprintTestFailResult>>().To(failResults);
			dependencyContainer.Bind<IntegrityTestPopupModel, IIntegrityTestPopupModel>().To<IntegrityTestPopupModel>();
			dependencyContainer.Bind<IntegrityTestPopupView, IIntegrityTestPopupView>().To<IntegrityTestPopupView>();
			dependencyContainer.Bind<IntegrityTestPopupPresenter>().To<IntegrityTestPopupPresenter>();

			onPopupOpenedCallback = onPopupOpened;

			EditorPopupProvider.CreateDefaultPopup(
				new DefaultPopupConfiguration
				{
					WindowTitle = "Integrity Tests",
					Width = 400,
					Height = 450,
					Mode = PopupMode.Windowed,
					AutoClose = AutoClose.NonePopupFocused
				},
				PopupInstanceOpened);
		}

		private static void PopupInstanceOpened(IDefaultPopup popup)
		{
			popupInstance = popup;
			popupInstance.OnClosed.Register(PopupInstanceClosed);
			CloneTreeAsset(popupInstance.Root);

			editorInstance = new IntegrityTestPopupEditor(
				dependencyContainer,
				dependencyContainer.Resolve<IntegrityTestPopupModel>(),
				popup.Root);
			onPopupOpenedCallback.Invoke(popupInstance);
		}

		private static void PopupInstanceClosed()
		{
			dependencyContainer.Dispose();
			dependencyContainer = null;

			editorInstance.Dispose();
			editorInstance = null;

			popupInstance.OnClosed.Unregister(PopupInstanceClosed);
			popupInstance = null;
		}

		private static void CloneTreeAsset(VisualElement root)
		{
			var visualTree =
				AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(VisualTreeAssetPath);
			visualTree.CloneTree(root);
		}
	}
}
