using UnityEngine.UIElements;

namespace Core.ECS.Editor.Inspector.Component.Field
{
	/// <summary>
	/// View of a field of a component in the <see cref="Inspector"/>.
	/// </summary>
	public interface IFieldView
	{
		/// <summary>
		/// The root element of the renderer to use.
		/// </summary>
		VisualElement RendererElement { set; }

		/// <summary>
		/// The tooltip to display for the field.
		/// </summary>
		string Tooltip { set; }

		/// <summary>
		/// Is the view visible in the component.
		/// </summary>
		bool IsVisible { set; }

		/// <summary>
		/// The root visual element of the view.
		/// </summary>
		VisualElement Root { get; }
	}
}
