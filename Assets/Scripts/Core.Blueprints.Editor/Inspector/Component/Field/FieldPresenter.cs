using System;
using System.Collections.Generic;
using Core.Blueprints.Editor.Models;
using Core.Blueprints.Editor.Models.Editor;
using Unity.Core.Editor.Popups;
using Unity.Core.Editor.Windows;

namespace Core.Blueprints.Editor.Inspector.Component.Field
{
	/// <summary>
	/// Presenter of an <see cref="IFieldModel"/> of an <see cref="IComponentModel"/> in the <see cref="IInspectorView"/>.
	/// </summary>
	public class FieldPresenter : BasePresenter<IFieldModel, IFieldView>, IDisposable
	{
		private readonly IFieldTestHub testHub;

		public FieldPresenter(IFieldModel model, IFieldView view, IFieldTestHub testHub) : base(model, view)
		{
			this.testHub = testHub;
			testHub.OnTestStateChanged.Register(UpdateTestState);

			Model.OnValueReset.Register(ResetField);
			Model.OnValueChanged.Register(ValueChanged);

			View.OnFieldEdited.Register(SetFieldEdited);
			View.OnResetClicked.Register(Model.ResetValue);
			View.OnOpenContextMenu.Register(OpenContextMenu);
			View.OnOpenTestPopup.Register(OpenTestPopup);

			View.Tooltip = Model.Tooltip;
			View.Resettable = Model.IsEdited;

			// TODO: The model should take care of set and update of the field value.
			// The renderer should NOT change the value in the field in the first place.
			Model.RefreshValue();
			View.InitializeRenderer(
				Model.FieldInfo,
				Model.OwningComponent.Definition,
				Model.CurrentValueOwner.Definition);

			UpdateTestState(testHub.TestState);
		}

		/// <inheritdoc />
		public void Dispose()
		{
			testHub.OnTestStateChanged.Unregister(UpdateTestState);
			Model.OnValueReset.Unregister(ResetField);
			Model.OnValueChanged.Unregister(ValueChanged);

			View.OnFieldEdited.Unregister(SetFieldEdited);
			View.OnResetClicked.Unregister(Model.ResetValue);
			View.OnOpenContextMenu.Unregister(OpenContextMenu);
			View.OnOpenTestPopup.Unregister(OpenTestPopup);
		}

		private void OpenContextMenu()
		{
			var parentButtons = new List<ContextButton>();
			foreach (IComponentModel inheritedComponent in Model.OwningComponent.InheritanceChain)
			{
				var button = new ContextButton(
					inheritedComponent.Owner.Name,
					() => { WriteValueToParent(inheritedComponent); },
					null);

				parentButtons.Add(button);
			}

			var writeToParentButton = new ContextButton(
				"Write to parent",
				Model.OwningComponent.IsInherited && Model.IsEdited,
				null,
				parentButtons.ToArray());

			var resetButton = new ContextButton(
				Model.CanInheritValue
					? $"Reset to parent ({Model.ComponentWithInheritedValue.Owner.Name})"
					: "Reset to default",
				Model.IsEdited,
				Model.ResetValue,
				null);

			EditorPopupProvider.CreateContextButtonPopup(
				new ContextButtonPopupConfiguration
				{
					MouseAlignment = PopupMouseAlignment.BottomRight,
					Buttons = new[]
					{
						writeToParentButton,
						resetButton
					}
				});
		}

		private void WriteValueToParent(IComponentModel inheritedComponent)
		{
			Model.WriteValueToParentComponent(inheritedComponent);
			View.Resettable = false;
		}

		private void ResetField()
		{
			View.Resettable = false;
			View.SetRendererSource(Model.CurrentValueOwner.Definition);
		}

		private void SetFieldEdited()
		{
			Model.IsEdited = true;
			View.Resettable = true;

			View.SetRendererSource(Model.OwningComponent.Definition);
		}

		private void ValueChanged(object value)
		{
			Model.IsEdited = true;
			View.SetRendererSource(Model.CurrentValueOwner.Definition);
		}

		private void UpdateTestState(TestState testState)
		{
			View.TestState = testState;
		}

		private void OpenTestPopup()
		{
			View.OpenTestPopup(testHub.FailResults, TestPopupOpened);
		}

		private void TestPopupOpened(IDefaultPopup popup) { }
	}
}
