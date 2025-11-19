using System;
using Core.Dependency;

namespace Unity.Core.View
{
	/// <summary>
	/// Provides functionality to load and unload scene views asynchronously.
	/// </summary>
    public interface ISceneViewLoader
	{
		/// <summary>
		/// Asynchronously loads a scene view.<br/>
		/// Use <see cref="UnloadSceneView"/> or <see cref="ViewHandle.Dispose"/> to return the requested scene view. This can happen at any time, even if loading of the requested scene has not been finished yet.
		/// </summary>
		/// <remarks>
		/// Each <see cref="SceneViewReference{T}"/> can only be loaded once at a time.
		/// </remarks>
		/// <param name="sceneViewReference">Reference to the scene view that shall be loaded.</param>
		/// <param name="onViewLoadedCallback">Called when the scene has been loaded.</param>
		/// <param name="dependencyResolver">The loaded view will have access to any type bound to this container.</param>
		/// <param name="activeOnLoad">If false, the scene will be loaded but not activated. E.g. for background loading.</param>
		/// <exception cref="ArgumentNullException">Thrown when <see cref="sceneViewReference"/> is <c>null</c>.</exception>
		/// <exception cref="InvalidOperationException">Thrown when request could not be performed. A possible reason is an invalid <see cref="sceneViewReference"/>.</exception>
		ViewHandle LoadSceneView<TViewInterface>(
		    SceneViewReference<TViewInterface> sceneViewReference,
		    Action<TViewInterface> onViewLoadedCallback,
		    IDependencyResolver dependencyResolver,
		    bool activeOnLoad = true)
		    where TViewInterface : class, IView;

		/// <inheritdoc cref="LoadSceneView{TView}(SceneViewReference{TView},Action{TView},IDependencyResolver,bool)"/>
		ViewHandle LoadSceneView<TViewInterface>(
		    SceneViewReference<TViewInterface> sceneViewReference,
		    Action<TViewInterface> onViewLoadedCallback,
		    bool activeOnLoad = true)
		    where TViewInterface : class, IView;

		/// <summary>
		/// Unload a scene view.<br/>
		/// This can happen at any time, even if loading of the requested scene has not been finished yet.
		/// </summary>
		/// <param name="viewHandle"></param>
		/// <param name="onViewUnloadedCallback"></param>
		void UnloadSceneView(ViewHandle viewHandle, Action onViewUnloadedCallback);
    }
}
