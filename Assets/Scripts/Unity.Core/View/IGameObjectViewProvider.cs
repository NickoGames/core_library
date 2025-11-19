using System;
using UnityEngine;

namespace Unity.Core.View
{
	/// <summary>
	/// Provides <see cref="GameObject"/> view instances and a comfortable way to release them.
	/// </summary>
    public interface IGameObjectViewProvider
	{
		/// <summary>
		/// Asynchronously provides an instance for the given <see cref="viewReference"/>.<br/>
		/// Use <see cref="ViewHandle.Dispose"/> to return the requested instance. This can happen at any time, even if the requested view has not been provided yet.
		/// </summary>
		/// <param name="viewReference">Reference to the requested view.</param>
		/// <param name="onViewLoadedCallback">Called when the view is ready to be used.</param>
		/// <param name="parent">The parent of the provided view.</param>
		/// <param name="instantiateInWorldSpace">Option to retain world space when attached to a parent.</param>
		/// <exception cref="ArgumentNullException">Thrown when <see cref="viewReference"/> is <c>null</c>.</exception>
		/// <exception cref="InvalidOperationException">Thrown when request could not be performed. A possible reason is an invalid <see cref="viewReference"/>.</exception>
		ViewHandle RequestView<TViewInterface>(
			PrefabViewReference<TViewInterface> viewReference,
			Action<TViewInterface> onViewLoadedCallback,
			Transform parent = null,
			bool instantiateInWorldSpace = false) where TViewInterface : class, IView;

		/// <inheritdoc cref="RequestView{TViewInterface}(PrefabViewReference{TViewInterface},Action{TViewInterface},Transform,bool)"/>
		ViewHandle RequestView<TViewInterface>(
			PrefabViewReference<TViewInterface> viewReference,
			Action<TViewInterface> onViewLoadedCallback,
			Vector3 position,
			Quaternion rotation,
			Transform parent = null) where TViewInterface : class, IView;
	}
}
