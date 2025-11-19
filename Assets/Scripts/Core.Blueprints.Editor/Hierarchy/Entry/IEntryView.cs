using System;
using System.Collections.Generic;
using Core.Blueprints.Editor.IntegrityTests.Tests;
using Core.Blueprints.Editor.Models.Editor;
using Core.Events;
using Unity.Core.Editor.Popups;
using UnityEngine.UIElements;

namespace Core.Blueprints.Editor.Hierarchy.Entry
{
	/// <summary>
	/// View of a blueprint entry in the <see cref="IHierarchyView"/>.
	/// </summary>
	public interface IEntryView
	{
		/// <summary>
		/// Will be called when the entry was clicked.
		/// </summary>
		IEvent OnSelected { get; }

		/// <summary>
		/// Will be called when the entry was clicked.
		/// </summary>
		IEvent OpenContextMenu { get; }

		/// <summary>
		/// Will be called when the displayed warnings were clicked.
		/// </summary>
		IEvent OnOpenTestPopup { get; }

		/// <summary>
		/// The root visual element of the view.
		/// </summary>
		VisualElement Root { get; }

		/// <summary>
		/// The root visual element to add children to.
		/// </summary>
		VisualElement ChildRoot { get; }

		/// <summary>
		/// The name of the blueprint to display.
		/// </summary>
		public string BlueprintName { set; }

		/// <summary>
		/// The folding of the entry
		/// </summary>
		public bool IsUnfolded { get; set; }

		/// <summary>
		/// Sets the entry to be selected or not.
		/// </summary>
		public bool IsSelected { set; }

		/// <summary>
		/// Sets the entry to be hovered or not.
		/// </summary>
		public bool IsHovered { set; }

		/// <summary>
		/// Sets the entry to be a child or not.
		/// </summary>
		public bool IsChild { set; }

		/// <summary>
		/// Sets the entry to be foldable or not.
		/// </summary>
		public bool Foldable { set; }

		/// <summary>
		/// Sets the entry to be visible or not.
		/// </summary>
		public bool IsVisible { set; }

		/// <summary>
		/// Sets the state displayed <see cref="TestState"/> of the entry.
		/// </summary>
		public TestState TestState { set; }

		/// <summary>
		/// Opens a popup to display the given <see cref="failResults"/>.
		/// </summary>
		void OpenTestPopup(IEnumerable<IBlueprintTestFailResult> failResults, Action<IDefaultPopup> onPopupOpened);
	}
}
