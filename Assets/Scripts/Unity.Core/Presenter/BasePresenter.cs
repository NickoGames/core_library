using System;
using Core.Logging;
using Unity.Core.View;

namespace Unity.Core.Presenter
{
	/// <summary>
	/// Responsible steering a <see cref="TView"/> and feeding it with data from the <see cref="TModel"/>.
	/// </summary>
	public abstract class BasePresenter<TModel, TView> : IDisposable
		where TModel : class
		where TView : class, IView
	{
		protected TModel Model { get; }

		protected TView View { get; }

		protected ILogger Logger { get; }

		protected BasePresenter(TModel model, TView view, ILogger logger)
		{
			Model = model ?? throw new ArgumentNullException(nameof(model));
			View = view ?? throw new ArgumentNullException(nameof(view));
			Logger = logger ?? throw new ArgumentNullException(nameof(logger));
		}

		/// <inheritdoc/>
		public abstract void Dispose();
	}
}
