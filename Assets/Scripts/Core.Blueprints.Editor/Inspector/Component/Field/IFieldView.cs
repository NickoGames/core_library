using System;
using System.Collections.Generic;
using System.Reflection;
using Core.Blueprints.Editor.IntegrityTests.Tests;
using Core.Blueprints.Editor.Models.Editor;
using Core.Events;
using Unity.Core.Editor.Popups;
using UnityEngine.UIElements;

namespace Core.Blueprints.Editor.Inspector.Component.Field
{
	/// <summary>
	/// View of a field from a component in the <see cref="IComponentView"/>.
	/// </summary>
	public interface IFieldView
	{
		/// <summary>
		/// Will be called when the value of the renderer was edited.
		/// </summary>
		IEvent OnFieldEdited { get; }

		/// <summary>
		/// Will be called when the reset button was clicked.
		/// </summary>
		IEvent OnResetClicked { get; }

		/// <summary>
		/// Will be called when the context menu for the field should be opened.
		/// </summary>
		IEvent OnOpenContextMenu { get; }

		/// <summary>
		/// Will be called when the displayed warning was clicked.
		/// </summary>
		IEvent OnOpenTestPopup { get; }

		/// <summary>
		/// The root visual element of the view.
		/// </summary>
		VisualElement Root { get; }

		/// <summary>
		/// The tooltip to display for the field.
		/// </summary>
		string Tooltip { set; }

		/// <summary>
		/// Can the field value be reset?
		/// </summary>
		bool Resettable { set; }

		/// <summary>
		/// Sets the state displayed <see cref="TestState"/> of the entry.
		/// </summary>
		TestState TestState { set; }

		/// <summary>
		/// Initializes the renderer for the field.<br/>
		/// The renderer will take care of displaying and editing the value as well as writing the value into the <see cref="targetComponent"/>.
		/// </summary>
		/// <param name="field">The field to display in the renderer.</param>
		/// <param name="targetComponent">The component to use as target when writing the value.</param>
		/// <param name="sourceComponent">The component to use as source to display the value.</param>
		void InitializeRenderer(
			FieldInfo field,
			IComponentDefinition targetComponent,
			IComponentDefinition sourceComponent);

		/// <summary>
		/// Sets the source of the value to display in the renderer.
		/// </summary>
		void SetRendererSource(IComponentDefinition sourceComponent);

		/// <summary>
		/// Opens a popup to display the given <see cref="failResults"/>.
		/// </summary>
		void OpenTestPopup(IEnumerable<IBlueprintTestFailResult> failResults, Action<IDefaultPopup> popupOpened);
	}
}
