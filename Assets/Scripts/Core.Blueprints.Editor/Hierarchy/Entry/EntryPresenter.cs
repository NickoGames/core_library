using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Core.Blueprints.Editor.IntegrityTests.Tests;
using Core.Blueprints.Editor.Models;
using Core.Blueprints.Editor.Models.Editor;
using Unity.Core.Editor.Popups;
using Unity.Core.Editor.Windows;
using UnityEditor;

namespace Core.Blueprints.Editor.Hierarchy.Entry
{
	/// <summary>
	/// Presenter of an entry in the <see cref="IHierarchyView"/>.
	/// </summary>
	public class EntryPresenter : BasePresenter<IBlueprintModel, IEntryView>, IDisposable
	{
		private bool isSelected;
		private readonly IBlueprintEditorModel editor;
		private readonly List<IBlueprintTestHub> testHubs = new();

		public EntryPresenter(
			IBlueprintModel model,
			IEntryView view,
			IBlueprintEditorModel editor) : base(model, view)
		{
			this.editor = editor;
			editor.OnSelectedBlueprintChanged.Register(SelectedBlueprintChanged);

			Model.OnNameChanged.Register(SetName);
			Model.OnVariantCountChanged.Register(VariantCountChanged);

			View.OpenContextMenu.Register(OpenContextMenu);
			View.OnSelected.Register(Select);
			View.OnOpenTestPopup.Register(OpenTestPopup);

			View.BlueprintName = CreateBlueprintName();

			SetSelected(Model == editor.SelectedBlueprint);

			RefreshTestHubs();
			TestStateChanged(TestState.TestsSucceed);
		}

		/// <inheritdoc />
		public void Dispose()
		{
			editor.OnSelectedBlueprintChanged.Unregister(SelectedBlueprintChanged);

			Model.OnNameChanged.Unregister(SetName);
			Model.OnVariantCountChanged.Unregister(VariantCountChanged);

			View.OnSelected.Unregister(Select);
			View.OpenContextMenu.Unregister(OpenContextMenu);
			View.OnOpenTestPopup.Unregister(OpenTestPopup);
		}

		private void SelectedBlueprintChanged(IBlueprintModel selectedBlueprint, IBlueprintModel previousBlueprint)
		{
			if (selectedBlueprint is null)
			{
				SetSelected(false);
				return;
			}

			SetSelected(
				selectedBlueprint == Model
				|| (selectedBlueprint.IsVariant && selectedBlueprint.GetParent().Id == Model.Id));
		}

		public void SetVisible(bool visible)
		{
			View.IsVisible = visible;
		}

		private void SetSelected(bool selected)
		{
			View.IsSelected = selected;
			isSelected = selected;
		}

		private void Select()
		{
			editor.SelectBlueprint(Model);
		}

		private void OpenContextMenu()
		{
			View.IsHovered = true;

			var deleteButton = new ContextButton("Delete", Delete, null);

			var duplicateButton = new ContextButton(
				"Duplicate",
				Duplicate,
				null);

			var createChildButton = new ContextButton(
				"Create Child",
				CreateChild,
				null);

			ContextButton setParentButton;
			if (isSelected)
			{
				setParentButton = new ContextButton(
					"Unset parent",
					Model.ParentId != BlueprintId.Invalid,
					UnsetParent,
					null);
			}
			else
			{
				setParentButton = new ContextButton(
					$"Set parent to {Model.Name}",
					SetParent,
					null);
			}

			var copyIdButton = new ContextButton(
				"Copy Id",
				true,
				() => { Clipboard.SetText(Model.Id.StringValue); });

			var variantIdButtons = new ContextButton[Model.VariantCount];
			int index = 0;
			foreach (IBlueprintModel variant in Model.Variants)
			{
				variantIdButtons[index] = new ContextButton(
					variant.VariantId.StringValue,
					() => { Clipboard.SetText(variant.Id.StringValue); });
				index++;
			}

			var copyVariantIdButton = new ContextButton(
				"Copy Variant's Id",
				Model.VariantCount > 0,
				null,
				variantIdButtons);

			EditorPopupProvider.CreateContextButtonPopup(
				new ContextButtonPopupConfiguration
				{
					MouseAlignment = PopupMouseAlignment.BottomRight,
					Buttons = new[]
					{
						deleteButton,
						duplicateButton,
						createChildButton,
						setParentButton,
						copyIdButton,
						copyVariantIdButton
					}
				},
				popup => { popup.OnClosed.Register(() => View.IsHovered = false); });
		}

		private void Duplicate()
		{
			IBlueprintModel duplicatedBlueprint = editor.Catalog.DuplicateBlueprint(Model);
			editor.SelectedBlueprint = duplicatedBlueprint;
		}

		private void CreateChild()
		{
			IBlueprintModel child = editor.Catalog.CreateBlueprint(Model);
			editor.SelectedBlueprint = child;
		}

		private void SetParent()
		{
			if (Model.IsChildOf(editor.SelectedBlueprint))
			{
				EditorUtility.DisplayDialog("Error", "You cannot parent a blueprint to a child of itself!", "Ok");
				return;
			}

			editor.SelectedBlueprint.SetParent(Model);
		}

		private void UnsetParent()
		{
			Model.SetParent(null);
		}

		private void Delete()
		{
			editor.Catalog.DeleteBlueprint(Model);
		}

		private void SetName(string newName)
		{
			View.BlueprintName = CreateBlueprintName();
		}

		private void VariantCountChanged(int variantCount)
		{
			View.BlueprintName = CreateBlueprintName();
			RefreshTestHubs();
		}

		private void RefreshTestHubs()
		{
			foreach (IBlueprintTestHub testHub in testHubs)
			{
				testHub.OnTestStateChanged.Unregister(TestStateChanged);
			}
			testHubs.Clear();

			IBlueprintTestHub modelTestHub = editor.Catalog.GetBlueprintTestHub(Model);
			modelTestHub.OnTestStateChanged.Register(TestStateChanged);
			testHubs.Add(modelTestHub);

			foreach (IBlueprintModel variant in Model.Variants)
			{
				IBlueprintTestHub variantTestHub = editor.Catalog.GetBlueprintTestHub(variant);
				variantTestHub.OnTestStateChanged.Register(TestStateChanged);
				testHubs.Add(variantTestHub);
			}
		}

		private void TestStateChanged(TestState testState)
		{
			if (testState == TestState.TestsRunning)
			{
				View.TestState = TestState.TestsRunning;
				return;
			}

			foreach (IBlueprintTestHub testHub in testHubs)
			{
				if (testHub.TestState == TestState.TestsFailed)
				{
					View.TestState = TestState.TestsFailed;
					return;
				}
			}

			View.TestState = TestState.TestsSucceed;
		}

		private void OpenTestPopup()
		{
			var failResults = new List<IBlueprintTestFailResult>();
			foreach (IBlueprintTestHub blueprintTestHub in testHubs)
			{
				failResults.AddRange(blueprintTestHub.FailResults);
			}

			View.OpenTestPopup(failResults, TestPopupOpened);
		}

		private void TestPopupOpened(IDefaultPopup popup) { }

		private string CreateBlueprintName()
		{
			return Model.VariantCount == 0 ? Model.Name : $"{Model.Name} [{Model.VariantCount}]";
		}
	}
}
