using System;
using System.Collections.Generic;
using Core.Blueprints.Editor.Inspector.Component.Field;
using Core.Blueprints.Editor.IntegrityTests.Tests;
using Core.Blueprints.Editor.Models;
using Core.Blueprints.Editor.Models.Editor;
using Core.Events;
using Unity.Core.Editor.Popups;
using UnityEngine.UIElements;

namespace Core.Blueprints.Editor.Inspector.Component
{
	/// <summary>
	/// View of an component item in the <see cref="IInspectorView"/>.
	/// </summary>
	public interface IComponentView
	{
		/// <summary>
		/// Will be called when the item was right clicked.
		/// </summary>
		IEvent OnOpenContextMenu { get; }

		/// <summary>
		/// Will be called when the delete button of the component was clicked.
		/// </summary>
		IEvent OnDelete { get; }

		/// <summary>
		/// Will be called when the displayed warnings was clicked.
		/// </summary>
		IEvent OnOpenTestPopup { get; }

		/// <summary>
		/// The root visual element of the view.
		/// </summary>
		VisualElement Root { get; }

		/// <summary>
		/// Sets the name of the component to display.
		/// </summary>
		/// <param name="name">The name to display.</param>
		void SetName(string name);

		/// <summary>
		/// Sets the folding of the component.
		/// </summary>
		public bool IsUnfolded { get; set; }

		/// <summary>
		/// Can the component be folded or unfolded.
		/// </summary>
		public bool IsFoldable { get; set; }

		/// <summary>
		/// Can the component be deleted.
		/// </summary>
		public bool IsDeletable { get; set; }

		/// <summary>
		/// The background color of the component header.
		/// </summary>
		public ComponentBackgroundColor BackgroundColor { set; }

		/// <summary>
		/// Sets the component to be visible or not.
		/// </summary>
		bool IsVisible { set; }

		/// <summary>
		/// Sets the state displayed <see cref="TestState"/> of the entry.
		/// </summary>
		public TestState TestState { set; }

		/// <summary>
		/// Adds a new field to the component field list.
		/// </summary>
		/// <param name="field">The info of the field.</param>
		IFieldView CreateFieldView(IFieldModel field);

		/// <summary>
		/// Opens a popup to display the given <see cref="failResults"/>.
		/// </summary>
		void OpenTestPopup(IEnumerable<IBlueprintTestFailResult> failResults, Action<IDefaultPopup> popupOpenedCallback);
	}
}
