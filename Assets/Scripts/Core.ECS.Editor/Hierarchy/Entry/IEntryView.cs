using Core.Events;
using UnityEngine.UIElements;

namespace Core.ECS.Editor.Hierarchy
{
	/// <summary>
	/// View of an entry in the <see cref="Hierarchy"/>.
	/// </summary>
	public interface IEntryView
	{
		/// <summary>
		/// Will be called when the entry was clicked.
		/// </summary>
		IEvent OnClick { get; }

		/// <summary>
		/// Name of the entry.
		/// </summary>
		string Name { set; }

		/// <summary>
		/// Sets the entry to be selected.
		/// </summary>
		bool IsSelected { set; }

		/// <summary>
		/// Sets the entry to be visible.
		/// </summary>
		bool IsVisible { set; }

		/// <summary>
		/// The root visual element of the view.
		/// </summary>
		VisualElement Root { get; }
	}
}
