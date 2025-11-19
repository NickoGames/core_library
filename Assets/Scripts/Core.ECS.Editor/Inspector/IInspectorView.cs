using System;
using Core.ECS.Editor.Inspector.Component;
using Core.ECS.Editor.Models;
using Core.Events;
using Unity.Core.Editor.ClassRendering;
using UnityEngine.UIElements;

namespace Core.ECS.Editor.Inspector
{
	/// <summary>
	/// View of the <see cref="Inspector"/>.
	/// </summary>
	public interface IInspectorView
	{
		/// <summary>
		/// Will be called when the search value for components changed.
		/// </summary>
		IEvent<string> OnSearchValueChanged { get; }

		/// <summary>
		/// Will be called when the blueprint of the <see cref="IEntityStateModel"/> should be opened in the blueprint editor.
		/// </summary>
		IEvent OnOpenBlueprintEditor { get; }

		/// <summary>
		/// Will be called when the displayed <see cref="IEntityStateModel"/> should be deleted.
		/// </summary>
		IEvent OnDelete { get; }

		/// <summary>
		/// Name to display.
		/// </summary>
		string Name { set; }

		/// <summary>
		/// The current search value for the components.
		/// </summary>
		public string SearchValue { get; }

		/// <summary>
		/// Element to contain the blueprint selection renderer.
		/// </summary>
		VisualElement BlueprintRendererElement { set; }

		/// <summary>
		/// Sets the blueprint selection to be enabled.
		/// </summary>
		bool SetBlueprintSelectionEnabled { set; }

		/// <summary>
		/// Sets the delete button to be enabled.
		/// </summary>
		bool SetDeleteEntityEnabled { set; }

		/// <summary>
		/// The root visual element of the view.
		/// </summary>
		VisualElement Root { get; }

		/// <summary>
		/// Creates a new <see cref="IComponentView"/> for the given type.
		/// </summary>
		/// <param name="type"></param>
		/// <returns></returns>
		IComponentView CreateComponentView(Type type);

		/// <summary>
		/// Removes all <see cref="IComponentView"/>s.
		/// </summary>
		void ClearComponents();
	}
}
