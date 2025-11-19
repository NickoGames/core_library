namespace Unity.Core.Editor.Windows
{
	/// <summary>
	/// Base class for presenters of the <see cref="MvpEditor{TModel,TView,TPresenter}"/>.
	/// </summary>
	/// <typeparam name="TModel">Type of the model.</typeparam>
	/// <typeparam name="TView">Type of the view.</typeparam>
	public abstract class BasePresenter<TModel, TView>
	{
		/// <summary>
		/// The model that the presenter works with.
		/// </summary>
		public TModel Model { get; }

		/// <summary>
		/// The view that the presenter works with.
		/// </summary>
		public TView View { get; }

		protected BasePresenter(TModel model, TView view)
		{
			Model = model;
			View = view;
		}
	}
}
