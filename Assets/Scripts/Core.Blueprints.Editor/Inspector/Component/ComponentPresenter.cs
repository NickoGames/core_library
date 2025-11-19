using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Blueprints.Editor.Inspector.Component.Field;
using Core.Blueprints.Editor.Models;
using Core.Blueprints.Editor.Models.Editor;
using Unity.Core.Editor.Popups;
using Unity.Core.Editor.Windows;

namespace Core.Blueprints.Editor.Inspector.Component
{
	/// <summary>
	/// Presenter of an component in the <see cref="IInspectorView"/>.
	/// </summary>
	public class ComponentPresenter : BasePresenter<IComponentModel, IComponentView>, IDisposable
	{
		public bool IsVisible { get; set; }

		private readonly IBlueprintEditorModel editor;
		private readonly IComponentTestHub testHub;
		private readonly Dictionary<IFieldModel, FieldPresenter> fieldPresenterByModel = new();

		public ComponentPresenter(
			IComponentModel model,
			IComponentView view,
			IBlueprintEditorModel editor,
			IComponentTestHub testHub) : base(model, view)
		{
			this.editor = editor;
			this.testHub = testHub;

			editor.OnInspectorComponentSearchValueChanged.Register(SearchValueChanged);
			testHub.OnTestStateChanged.Register(UpdateTestState);

			View.OnOpenContextMenu.Register(OpenContextMenu);
			View.OnDelete.Register(Delete);
			View.OnOpenTestPopup.Register(OpenTestPopup);

			View.SetName(CreateComponentName());

			View.IsFoldable = Model.FieldCount > 0;
			View.IsDeletable = !Model.IsInherited;
			View.BackgroundColor = Model.IsInherited ? ComponentBackgroundColor.Green : ComponentBackgroundColor.Gray;
			View.IsVisible = ComponentFitsFilter(editor.InspectorComponentSearchValue);

			UpdateTestState(testHub.TestState);
			CreateFields();
		}

		/// <inheritdoc />
		public void Dispose()
		{
			editor.OnInspectorComponentSearchValueChanged.Unregister(SearchValueChanged);

			testHub.OnTestStateChanged.Unregister(UpdateTestState);

			View.OnOpenContextMenu.Unregister(OpenContextMenu);
			View.OnDelete.Unregister(Delete);
			View.OnOpenTestPopup.Unregister(OpenTestPopup);

			foreach (FieldPresenter fieldPresenter in fieldPresenterByModel.Values)
			{
				fieldPresenter.Dispose();
			}
		}

		private void SearchValueChanged(string searchValue)
		{
			View.IsVisible = ComponentFitsFilter(searchValue);
		}

		private bool ComponentFitsFilter(string filter)
		{
			return string.IsNullOrEmpty(filter)
			       || Model.ComponentName
			               .ToUpper()
			               .Contains(filter.ToUpper());
		}

		private string CreateComponentName()
		{
			var nameBuilder = new StringBuilder(Model.ComponentName);

			if (Model.IsInherited)
			{
				nameBuilder.Append("\t(");
				nameBuilder.Append(Model.InheritanceChain[Model.InheritanceChain.Length - 1].Owner.Name);
				nameBuilder.Append(")");
			}

			return nameBuilder.ToString();
		}

		private void CreateFields()
		{
			foreach (IFieldModel field in Model.Fields)
			{
				IFieldTestHub fieldTestHub = testHub.GetFieldTestHub(field);
				IFieldView view = View.CreateFieldView(field);
				var presenter = new FieldPresenter(field, view, fieldTestHub);

				fieldPresenterByModel.Add(field, presenter);
			}
		}

		private void OpenContextMenu()
		{
			var deleteButton = new ContextButton(
				"Delete Component",
				!Model.IsInherited,
				Delete,
				null);

			var resetButton = new ContextButton(
				"Reset component",
				Model.Fields.ToList().Find(field => field.IsEdited) != null,
				() =>
				{
					foreach (IFieldModel field in Model.Fields)
					{
						field.ResetValue();
					}
				},
				null);

			var parentButtons = new List<ContextButton>();
			IBlueprintModel parent = Model.Owner.GetParent();
			while (parent != null)
			{
				IBlueprintModel currentParent = parent;
				var button = new ContextButton(
					parent.Name,
					() => { MoveComponentToParent(Model, currentParent); },
					null);

				parentButtons.Add(button);
				parent = parent.GetParent();
			}

			var moveToParentButton = new ContextButton(
				"Move to parent",
				!Model.IsInherited && Model.Owner.GetParent() != null,
				null,
				parentButtons.ToArray());

			ContextButton foldingButton;
			if (View.IsUnfolded)
			{
				foldingButton = new ContextButton(
					"Fold",
					Model.FieldCount> 0,
					() => View.IsUnfolded = false,
					null);
			}
			else
			{
				foldingButton = new ContextButton(
					"Unfold",
					Model.FieldCount > 0,
					() => View.IsUnfolded = true,
					null);
			}

			EditorPopupProvider.CreateContextButtonPopup(
				new ContextButtonPopupConfiguration
				{
					MouseAlignment = PopupMouseAlignment.BottomRight,
					Buttons = new[]
					{
						deleteButton,
						resetButton,
						moveToParentButton,
						foldingButton
					}
				});
		}

		private void Delete()
		{
			Model.Owner.DeleteComponent(Model);
		}

		private void MoveComponentToParent(IComponentModel component, IBlueprintModel parentBlueprint)
		{
			parentBlueprint.CreateComponent(component.DefinitionType);

			View.SetName(CreateComponentName());
			View.IsDeletable = false;
			View.BackgroundColor = Model.IsInherited ? ComponentBackgroundColor.Green : ComponentBackgroundColor.Gray;
		}

		private void UpdateTestState(TestState testState)
		{
			View.TestState = testState;
		}

		private void OpenTestPopup()
		{
			View.OpenTestPopup(testHub.FailResults, TestPopupOpened);
		}

		private void TestPopupOpened(IDefaultPopup testPopup) { }
	}
}
