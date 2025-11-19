using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Unity.Core.AssetLoading
{
	/// <summary>
	/// Provides <see cref="GameObject"/> instances and a comfortable way to release them.
	/// </summary>
	public interface IGameObjectProvider
	{
		/// <summary>
		/// Asynchronously provides an instance for the given <see cref="gameObjectReference"/>.<br/>
		/// Use <see cref="AssetHandle.Dispose"/> to return the requested instance. This can happen at any time, even if the requested view has not been provided yet.
		/// </summary>
		/// <param name="gameObjectReference">Reference to the requested asset.</param>
		/// <param name="onGameObjectReadyCallback">Called when the asset is ready to be used.</param>
		/// <param name="parent">The parent of the provided asset.</param>
		/// <param name="instantiateInWorldSpace">Option to retain world space when attached to a parent.</param>
		/// <exception cref="ArgumentNullException">Thrown when <see cref="gameObjectReference"/> is <c>null</c>.</exception>
		/// <exception cref="InvalidOperationException">Thrown when request could not be performed. A possible reason is an invalid <see cref="gameObjectReference"/>.</exception>
		AssetHandle RequestGameObject(
			AssetReferenceGameObject gameObjectReference,
			Action<GameObject> onGameObjectReadyCallback,
			Transform parent = null,
			bool instantiateInWorldSpace = false);

		/// <inheritdoc cref="RequestGameObject(AssetReferenceGameObject,Action{GameObject},Transform,bool)"/>
		AssetHandle RequestGameObject(
			AssetReferenceGameObject gameObjectReference,
			Action<GameObject> onGameObjectReadyCallback,
			Vector3 position,
			Quaternion rotation,
			Transform parent = null);
	}
}
