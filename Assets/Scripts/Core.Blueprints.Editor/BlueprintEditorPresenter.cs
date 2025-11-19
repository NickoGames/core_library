using System;
using System.Collections.Generic;
using System.Linq;
using Core.Blueprints.Editor.Inspector;
using Core.Blueprints.Editor.Hierarchy;
using Core.Blueprints.Editor.IntegrityTests;
using Core.Blueprints.Editor.IntegrityTests.Tests;
using Core.Blueprints.Editor.Models.Editor;
using Core.Blueprints.Editor.ResolveMenu;
using Unity.Core.Editor.Popups;
using Unity.Core.Editor.Windows;
using UnityEngine;

namespace Core.Blueprints.Editor
{
	/// <summary>
	/// Presenter of the <see cref="BlueprintEditor{TEditorModel}"/>.
	/// </summary>
	public class BlueprintEditorPresenter : BasePresenter<IBlueprintEditorModel, IBlueprintEditorView>, IDisposable
	{
		private readonly HierarchyPresenter hierarchyPresenter;
		private readonly InspectorPresenter inspectorPresenter;
		private readonly ResolveMenuPresenter resolveMenuPresenter;

		public BlueprintEditorPresenter(
			IBlueprintEditorModel model,
			IBlueprintEditorView view) : base(model, view)
		{
			hierarchyPresenter = new HierarchyPresenter(Model, View.HierarchyView);
			inspectorPresenter = new InspectorPresenter(Model, View.InspectorView);
			resolveMenuPresenter = new ResolveMenuPresenter(Model.Catalog, View.ResolveMenuView);

			Model.Catalog.OnTestStateChanged.Register(TestStateChanged);
			Model.Catalog.OnTestProgressChanged.Register(TestProgressChanged);

			View.OnRunTests.Register(Model.Catalog.RunTests);
			View.OnReload.Register(Model.Catalog.Reload);
			View.OnKeyPressed.Register(KeyPressed);
			View.OnOpenTestPopup.Register(OpenTestPopup);

			TestStateChanged(model.Catalog.TestState);
		}

		/// <inheritdoc />
		public void Dispose()
		{
			Model.Catalog.OnTestStateChanged.Unregister(TestStateChanged);
			Model.Catalog.OnTestProgressChanged.Unregister(TestProgressChanged);

			View.OnRunTests.Unregister(Model.Catalog.RunTests);
			View.OnReload.Unregister(Model.Catalog.Reload);
			View.OnKeyPressed.Unregister(KeyPressed);
			View.OnOpenTestPopup.Unregister(OpenTestPopup);

			hierarchyPresenter.Dispose();
			inspectorPresenter.Dispose();
			resolveMenuPresenter.Dispose();
		}

		private void TestStateChanged(TestState testState)
		{
			switch (testState)
			{
				case TestState.NoTests:
					View.TestCaption = "No Tests Available";
					break;
				case TestState.TestsRunning:
					View.TestCaption = "Tests Running";
					break;
				case TestState.TestsSucceed:
					View.TestCaption = "All Tests Succeed";
					View.FailedTests = 0;
					break;
				case TestState.TestsFailed:
					View.TestCaption = "Tests finished";
					View.TestProgress = 1;
					View.FailedTests = Model.Catalog.FailedTestAmount;
					break;
				default:
					throw new ArgumentOutOfRangeException(nameof(testState), testState, null);
			}
		}

		private void TestProgressChanged(float progress)
		{
			View.TestProgress = progress;
			View.FailedTests = Model.Catalog.FailedTestAmount;
		}

		private void KeyPressed(KeyCode keyCode, bool shiftPressed)
		{
			switch (keyCode)
			{
				case KeyCode.UpArrow:
					if (Model.SelectedBlueprint == null)
					{
						Model.SelectedBlueprint = Model.Catalog.GetBlueprints().First();
						return;
					}
					hierarchyPresenter.SelectBlueprintAbove();
					break;
				case KeyCode.DownArrow:
					if (Model.SelectedBlueprint == null)
					{
						Model.SelectedBlueprint = Model.Catalog.GetBlueprints().First();
						return;
					}
					hierarchyPresenter.SelectBlueprintBelow();
					break;
				case KeyCode.RightArrow:
					if (shiftPressed)
					{
						inspectorPresenter.DisplayNextVariant();
					}
					else if (Model.SelectedBlueprint != null)
					{
						hierarchyPresenter.SetBlueprintFolding(Model.SelectedBlueprint, true);
					}
					break;
				case KeyCode.LeftArrow:
					if (shiftPressed)
					{
						inspectorPresenter.DisplayPreviousVariant();
					}
					else if (Model.SelectedBlueprint != null)
					{
						hierarchyPresenter.SetBlueprintFolding(Model.SelectedBlueprint, false);
					}
					break;
			}
		}

		private void OpenTestPopup()
		{
			var failResults = new List<IBlueprintTestFailResult>();
			foreach (IBlueprintTestReport testReport in Model.Catalog.TestReports)
			{
				failResults.AddRange(testReport.FailResults);
			}

			View.OpenTestPopup(failResults, OnPopupOpened);
		}

		private void OnPopupOpened(IDefaultPopup popup) { }
	}
}
