using System;
using System.Collections.Generic;
using Core.Blueprints.Editor.Inspector;
using Core.Blueprints.Editor.Hierarchy;
using Core.Blueprints.Editor.IntegrityTests.Tests;
using Core.Blueprints.Editor.ResolveMenu;
using Core.Events;
using Unity.Core.Editor.Popups;
using UnityEngine;
using UnityEngine.UIElements;

namespace Core.Blueprints.Editor
{
	/// <summary>
	/// View of the <see cref="BlueprintEditor{TEditorModel}"/>.
	/// </summary>
	public interface IBlueprintEditorView : IDisposable
	{
		/// <summary>
		/// Will be called when all test should run again.
		/// </summary>
		IEvent OnRunTests { get; }

		/// <summary>
		/// Will be called when the reload button was clicked.
		/// </summary>
		IEvent OnReload { get; }

		/// <summary>
		/// Will be called when any key in the editor was pressed.<br/>
		/// The bool will be true in case the shift key was pressed as well.
		/// </summary>
		IEvent<KeyCode, bool> OnKeyPressed { get; }

		/// <summary>
		/// Will be called when the displayed warnings was clicked.
		/// </summary>
		IEvent OnOpenTestPopup { get; }

		/// <summary>
		/// View of the blueprint list of the editor.
		/// </summary>
		IHierarchyView HierarchyView { get; }

		/// <summary>
		/// View of the blueprint editor part of the editor.
		/// </summary>
		IInspectorView InspectorView { get; }

		/// <summary>
		/// View of the resolve menu of the editor.
		/// </summary>
		IResolveMenuView ResolveMenuView { get; }

		/// <summary>
		/// The root visual element of the view.
		/// </summary>
		VisualElement Root { get; }

		/// <summary>
		/// The caption to display for te progress bar.
		/// </summary>
		string TestCaption { set; }

		/// <summary>
		/// The progress to display in the bar.
		/// </summary>
		/// <remarks>
		/// The progress should be between 0 and 1.
		/// </remarks>
		float TestProgress { set; }

		/// <summary>
		/// The amount of failed tests to display.
		/// </summary>
		int FailedTests { set; }

		/// <summary>
		/// Opens a popup to display the given <see cref="failResults"/>.
		/// </summary>
		void OpenTestPopup(IEnumerable<IBlueprintTestFailResult> failResults, Action<IDefaultPopup> onPopupOpened);
	}
}
