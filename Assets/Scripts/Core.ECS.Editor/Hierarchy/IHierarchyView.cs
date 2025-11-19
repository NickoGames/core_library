using Core.Events;
using UnityEngine.UIElements;

namespace Core.ECS.Editor.Hierarchy
{
	/// <summary>
	/// View of the <see cref="Hierarchy"/>.
	/// </summary>
	public interface IHierarchyView
	{
		/// <summary>
		/// Will be called when a new entity should be created.
		/// </summary>
		IEvent OnCreateEntity { get; }

		/// <summary>
		/// Will be called when the entity search value changed.
		/// </summary>
		IEvent<string> OnSearchValueChanged { get; }

		/// <summary>
		/// The current entity search value.
		/// </summary>
		string SearchValue { get; }

		/// <summary>
		/// The root visual element of the view.
		/// </summary>
		VisualElement Root { get; }

		/// <summary>
		/// Sets the button to create entities enabled.
		/// </summary>
		bool SetCreateEntityButtonEnabled { set; }

		/// <summary>
		/// Creates a new <see cref="IEntryView"/> for the given <see cref="EntityId"/>.
		/// </summary>
		IEntryView CreateEntry(EntityId entityId);

		/// <summary>
		/// Deletes the <see cref="IEntryView"/> for the given <see cref="EntityId"/>.
		/// </summary>
		/// <param name="entityId"></param>
		void DeleteEntry(EntityId entityId);

		/// <summary>
		/// Deletes all <see cref="IEntryView"/>s.
		/// </summary>
		void ClearEntries();
	}
}
