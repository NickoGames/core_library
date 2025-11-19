using System;
using Core.ECS.Editor.Models;

namespace Core.ECS.Editor.Hierarchy
{
	/// <summary>
	/// Presenter of an entry in the <see cref="Hierarchy"/>.
	/// </summary>
	public class EntryPresenter : IDisposable
	{
		public IEntityStateModel Model { get; }
		public IEntryView View { get; }

		/// <summary>
		/// Sets the entry to be visible.
		/// </summary>
		public bool IsVisible
		{
			set { View.IsVisible = value; }
		}

		public EntryPresenter(IEntityStateModel model, IEntryView view)
		{
			Model = model;
			View = view;

			Model.OnSelectionChanged.Register(SelectionChanged);
			Model.OnBlueprintChanged.Register(BlueprintChanged);

			View.Name = Model.Name;
			View.OnClick.Register(EntryClicked);

			View.IsSelected = model.IsSelected;
		}

		/// <inheritdoc />
		public void Dispose()
		{
			Model.OnSelectionChanged.Unregister(SelectionChanged);
			Model.OnBlueprintChanged.Unregister(BlueprintChanged);

			View.OnClick.Unregister(EntryClicked);
		}

		private void SelectionChanged(IEntityStateModel entity, bool isSelected)
		{
			View.IsSelected = isSelected;
		}

		private void BlueprintChanged()
		{
			View.Name = Model.Name;
		}

		private void EntryClicked()
		{
			Model.IsSelected = true;
		}
	}
}
