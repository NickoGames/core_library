using System.Reflection;
using Core.ECS.Editor.Inspector.Component.Field;
using Core.Events;
using UnityEngine.UIElements;

namespace Core.ECS.Editor.Inspector.Component
{
	/// <summary>
	/// View of an component in the <see cref="Inspector"/>.
	/// </summary>
	public interface IComponentView
	{
		/// <summary>
		/// Will be called when the folding of the component changed.
		/// </summary>
		IEvent<bool> OnFoldingChanged { get; }

		/// <summary>
		/// Name of the component to display.
		/// </summary>
		string Name { set; }

		/// <summary>
		/// True if the component is folded.
		/// </summary>
		/// <remarks>
		/// Changing this will call the <see cref="OnFoldingChanged"/> event.
		/// </remarks>
		bool IsUnfolded { get; set; }

		/// <summary>
		/// Sets the component to be visible.
		/// </summary>
		bool IsVisible { set; }

		/// <summary>
		/// Sets the component to be editable.
		/// </summary>
		bool IsEditable { set; }

		/// <summary>
		/// Can the component be folded?
		/// </summary>
		bool IsFoldable { set; }

		/// <summary>
		/// The roo visual element.
		/// </summary>
		VisualElement Root { get; }

		/// <summary>
		/// Creates a new <see cref="IFieldView"/> for the given <see cref="FieldInfo"/>.
		/// </summary>
		IFieldView CreateFieldView(FieldInfo fieldInfo);
	}
}
