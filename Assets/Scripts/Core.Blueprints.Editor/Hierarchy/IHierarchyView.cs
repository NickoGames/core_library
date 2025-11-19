using Core.Blueprints.Editor.Hierarchy.Entry;
using Core.Blueprints.Editor.Models;
using Core.Events;
using UnityEngine.UIElements;

namespace Core.Blueprints.Editor.Hierarchy
{
	/// <summary>
	/// View of the <see cref="Hierarchy"/>.
	/// </summary>
	public interface IHierarchyView
	{
		/// <summary>
		/// Will be called when the create button was clicked.
		/// </summary>
		IEvent OnCreateBlueprint { get; }

		/// <summary>
		/// Will be called when the search value for blueprints has changed.
		/// </summary>
		IEvent<string> OnBlueprintSearchValueChanged { get; }

		/// <summary>
		/// Will be called when the current blueprint should be unselected.
		/// </summary>
		IEvent OnUnselectBlueprint { get; }

		/// <summary>
		/// Sets the search value for the blueprints.
		/// </summary>
		string BlueprintSearchValue { set; }

		/// <summary>
		/// The root visual element of the view.
		/// </summary>
		public VisualElement Root { get; }

		/// <summary>
		/// Creates a new view for an entry in the blueprint selection list.
		/// </summary>
		/// <param name="blueprint">Blueprint to create the view for.</param>
		/// <param name="index">Index of the view in the list.</param>
		/// <param name="parentView">The parent of the new view. If null, the view has no parent in the list.</param>
		/// <returns>The created view.</returns>
		IEntryView CreateEntryView(IBlueprintModel blueprint, int index, IEntryView parentView = null);

		/// <summary>
		/// Sets the index of an <see cref="IEntryView"/> in the list.
		/// </summary>
		/// <param name="blueprint">Blueprint the view belongs to.</param>
		/// <param name="index">Index to move it to.</param>
		void SetEntryViewIndex(IBlueprintModel blueprint, int index);

		/// <summary>
		/// Removes the entry view associated with the given blueprint id.
		/// </summary>
		/// <param name="blueprint">Blueprint the view belongs to.</param>
		void DestroyEntryView(IBlueprintModel blueprint);

		/// <summary>
		/// Sets the parent of the given entry view.
		/// </summary>
		/// <param name="blueprint">Blueprint to parent.</param>
		/// <param name="parent">The new blueprint parent.</param>
		/// <param name="index">Index of the view.</param>
		void SetEntryParent(IBlueprintModel blueprint, IBlueprintModel parent, int index);

		///  <summary>
		///  Searches the <see cref="IEntryView"/> hierarchically above the given view.
		///  </summary>
		///  <param name="view">The view to search from.</param>
		///  <param name="viewAbove">The view above the given view.</param>
		///  <returns>True if there was a view above.</returns>
		bool TryGetViewAbove(IEntryView view, out IEntryView viewAbove);

		/// <summary>
		/// Searches the <see cref="IEntryView"/> hierarchically below the given view.
		/// </summary>
		/// <param name="view">The view to search from.</param>
		/// <param name="viewBelow">The view below the given view.</param>
		///  <returns>True if there was a view below.</returns>
		bool TryGetViewBelow(IEntryView view, out IEntryView viewBelow);
	}
}
