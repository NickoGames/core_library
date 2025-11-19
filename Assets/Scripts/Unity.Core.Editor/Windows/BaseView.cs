using UnityEngine.UIElements;

namespace Unity.Core.Editor.Windows
{
	/// <summary>
	/// Base class for views of the <see cref="MvpEditor{TModel,TView,TPresenter}"/>.
	/// </summary>
	public abstract class BaseView
	{
		/// <summary>
		/// The root visual element of the view.
		/// </summary>
		public VisualElement Root { get; }

		protected BaseView(VisualElement root)
		{
			Root = root;
		}
	}
}
