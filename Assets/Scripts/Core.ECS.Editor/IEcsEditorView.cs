using System;
using Core.ECS.Editor.Hierarchy;
using Core.ECS.Editor.Inspector;
using Core.ECS.Editor.Models;
using Core.Events;
using UnityEngine.UIElements;

namespace Core.ECS.Editor
{
	/// <summary>
	/// View of the <see cref="EcsEditor"/>.
	/// </summary>
	public interface IEcsEditorView : IDisposable
	{
		/// <summary>
		/// Will be called when the ecs state selection should be opened.
		/// </summary>
		IEvent OnOpenStateSelection { get; }

		/// <summary>
		/// Will be called when the name of the current state was changed.
		/// </summary>
		IEvent<string> OnStateNameChanged { get; }

		/// <summary>
		/// Will be called when a new state should be created.
		/// </summary>
		IEvent OnCreateState { get; }

		/// <summary>
		/// Will be called when the current state should be deleted.
		/// </summary>
		IEvent OnDeleteState { get; }

		/// <summary>
		/// Will be called when the editor data should be reloaded.
		/// </summary>
		IEvent OnReload { get; }

		/// <summary>
		/// Will be called when the hidden fields should be shown or not.
		/// </summary>
		IEvent<bool> OnShowHiddenFieldsChanged { get; }

		/// <summary>
		/// The name to display for the selected <see cref="IEcsStateModel"/>.
		/// </summary>
		string SelectedEcsStateName { set; }

		/// <summary>
		/// Sets the name input to be enabled or disabled.
		/// </summary>
		bool SetNameInputEnabled { set; }

		/// <summary>
		/// Sets the create button to be enabled.
		/// </summary>
		bool SetCreateButtonEnabled { set; }

		/// <summary>
		/// Sets the delete button to be enabled.
		/// </summary>
		bool SetDeleteButtonEnabled { set; }

		/// <summary>
		/// The root visual element of the view.
		/// </summary>
		VisualElement Root { get; }

		IHierarchyView HierarchyView { get; }

		IInspectorView InspectorView { get; }

		/// <summary>
		/// Adds an additional element to the header.
		/// </summary>
		void AddHeaderElement(VisualElement element);

		/// <summary>
		/// Removes an element from the header that was added using <see cref="AddHeaderElement"/>.
		/// </summary>
		void RemoveHeaderElement(VisualElement element);
	}
}
