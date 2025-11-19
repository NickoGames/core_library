using System;
using Core.ECS.Editor.Models;
using Unity.Core.Editor.ClassRendering.FieldRenderer;
using UnityEngine.UIElements;

namespace Core.ECS.Editor.Inspector.Component.Field
{
	/// <summary>
	/// Presenter of a field of a component in the <see cref="Inspector"/>.
	/// </summary>
	public class FieldPresenter : IDisposable
	{
		public IFieldModel Model { get; }
		public IFieldView View { get; }

		/// <summary>
		/// Shows the field even it is hidden.
		/// </summary>
		public bool ShowIfHidden
		{
			set { View.IsVisible = value || Model.IsVisible; }
		}

		private BaseFieldRenderer renderer;

		public FieldPresenter(IFieldModel model, IFieldView view)
		{
			Model = model;
			View = view;

			CreateRenderer();

			View.Tooltip = model.Tooltip;
			View.IsVisible = model.IsVisible;
		}

		/// <inheritdoc />
		public void Dispose()
		{
			Model.UnregisterRenderer(renderer);
		}

		private void CreateRenderer()
		{
			if (Model.RendererProvider.TryCreateFieldRenderer(
				Model.FieldInfo,
				Model.OwningComponent.ComponentState,
				out renderer))
			{
				View.RendererElement = renderer.FieldElement;
				Model.RegisterRenderer(renderer);
			}
			else
			{
				View.RendererElement = new Label($"Type {Model.FieldType} not supported!");
			}
		}
	}
}
