using System;
using Core.Factory;
using UnityEngine.UIElements;

namespace Unity.Core.Editor.Windows
{
	/// <summary>
	/// Base class for custom editors that implements the MVP pattern.
	/// </summary>
	public abstract class MvpEditor<TModel, TViewInterface, TView, TPresenter> : IDisposable
		where TModel : class
		where TViewInterface : class
		where TView : class, TViewInterface, IDisposable
		where TPresenter : class, IDisposable
	{
		protected TModel Model { get; }
		public TView View { get; }
		protected TPresenter Presenter { get; }

		protected MvpEditor(IFactory factory, TModel model, VisualElement root)
		{
			Model = model;
			View = factory.Create<TView, VisualElement>(root);
			Presenter = factory.Create<TPresenter, TModel, TViewInterface>(Model, View);
		}

		/// <inheritdoc />
		public void Dispose()
		{
			View.Dispose();
			Presenter.Dispose();

			OnDispose();
		}

		protected abstract void OnDispose();
	}
}
