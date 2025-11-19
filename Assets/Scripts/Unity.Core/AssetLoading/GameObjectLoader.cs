using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using ILogger = Core.Logging.ILogger;

namespace Unity.Core.AssetLoading
{
	/// <summary>
	/// Provides gameObject instances by loading the referenced asset into memory with the first call.<br/>
	/// The loaded asset will be unloaded from memory when the last created instance is returned.
	/// </summary>
	/// <remarks>
	/// Builds up on Unity's Addressable system.
	/// </remarks>
	public class GameObjectLoader : IGameObjectProvider, IAssetReleaser, IDisposable
	{
		private readonly ILogger logger;
		
		private readonly Dictionary<AssetHandle, AsyncOperationHandle<GameObject>> loadingHandlesByAssetHandles =
			new Dictionary<AssetHandle, AsyncOperationHandle<GameObject>>();
		
		private readonly Dictionary<AssetHandle, AsyncOperationHandle<GameObject>> loadedHandlesByAssetHandles =
			new Dictionary<AssetHandle, AsyncOperationHandle<GameObject>>();
		
		private bool isDisposed;
		
		public GameObjectLoader(ILogger logger)
		{
			this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
		}

		/// <inheritdoc />
		public AssetHandle RequestGameObject(
			AssetReferenceGameObject gameObjectReference,
			Action<GameObject> onGameObjectReadyCallback,
			Transform parent = null,
			bool instantiateInWorldSpace = false)
		{
			if (gameObjectReference == null)
			{
				throw new ArgumentNullException(nameof(gameObjectReference));
			}

			if (onGameObjectReadyCallback == null)
			{
				throw new ArgumentNullException(nameof(onGameObjectReadyCallback));
			}

			if (isDisposed)
			{
				throw new ObjectDisposedException(nameof(GameObjectLoader));
			}
			
			var assetHandle = AssetHandle.New(this);

			AsyncOperationHandle<GameObject> loadingHandle = 
				Addressables.InstantiateAsync(gameObjectReference, parent, instantiateInWorldSpace, false);
			loadingHandle.Completed += handle => OnInstantiated(handle, assetHandle, onGameObjectReadyCallback);
			loadingHandlesByAssetHandles.Add(assetHandle, loadingHandle);

			return assetHandle;
		}

		/// <inheritdoc />
		public AssetHandle RequestGameObject(
			AssetReferenceGameObject gameObjectReference,
			Action<GameObject> onGameObjectReadyCallback,
			Vector3 position,
			Quaternion rotation,
			Transform parent = null)
		{
			if (gameObjectReference == null)
			{
				throw new ArgumentNullException(nameof(gameObjectReference));
			}

			if (onGameObjectReadyCallback == null)
			{
				throw new ArgumentNullException(nameof(onGameObjectReadyCallback));
			}

			if (isDisposed)
			{
				throw new ObjectDisposedException(nameof(GameObjectLoader));
			}
			
			var assetHandle = AssetHandle.New(this);

			AsyncOperationHandle<GameObject> loadingHandle = 
				Addressables.InstantiateAsync(gameObjectReference, position, rotation, parent, false);
			loadingHandle.Completed += handle => OnInstantiated(handle, assetHandle, onGameObjectReadyCallback);
			loadingHandlesByAssetHandles.Add(assetHandle, loadingHandle);

			return assetHandle;
		}
		
		private void OnInstantiated(
			AsyncOperationHandle<GameObject> loadingHandle,
			AssetHandle assetHandle,
			Action<GameObject> onGameObjectLoadedCallback)
		{
			if (!loadingHandlesByAssetHandles.TryGetValue(
				    assetHandle,
				    out AsyncOperationHandle<GameObject> loadedHandle))
			{
				// AssetHandle has already been disposed.
				ReleaseInternal(loadingHandle);
				return;
			}
			
			Debug.Assert(loadedHandle.Equals(loadingHandle));
			
			bool removed = loadingHandlesByAssetHandles.Remove(assetHandle);
			Debug.Assert(removed);
			
			loadedHandlesByAssetHandles.Add(assetHandle, loadingHandle);

			GameObject gameObject = loadingHandle.Result;
			if (gameObject == null)
			{
				throw new InvalidOperationException(
					$"Failed to instantiate gameObject {loadingHandle}.");
			}
			
			onGameObjectLoadedCallback?.Invoke(gameObject);
		}
		
		public void ReleaseAsset(AssetHandle assetHandle)
		{
			if (isDisposed)
			{
				// This is called by AssetHandle.Dispose and should not create an exception.
				// The AssetHandle is already disposed when this instance is already dispose.
				return;
			}

			if (loadingHandlesByAssetHandles.Remove(assetHandle))
			{
				// Loading not finished yet
				// OnInstantiated will now take care when loaded eventually.
				return;
			}

			if (!loadedHandlesByAssetHandles.TryGetValue(
				assetHandle,
				out AsyncOperationHandle<GameObject> loadedHandle))
			{
				// GameObject has already been disposed.
				return;
			}

			bool removed = loadedHandlesByAssetHandles.Remove(assetHandle);
			Debug.Assert(removed);

			ReleaseInternal(loadedHandle);
		}

		private void ReleaseInternal(AsyncOperationHandle<GameObject> loadingHandle)
		{
			try
			{
				Addressables.Release(loadingHandle);
			}
			catch (Exception e)
			{
				logger.Exception?.LogException(e);
			}
		}

		/// <inheritdoc />
		public void Dispose()
		{
			if (isDisposed)
			{
				return;
			}

			foreach (AsyncOperationHandle<GameObject> loadedHandle in loadingHandlesByAssetHandles.Values)
			{
				ReleaseInternal(loadedHandle);
			}
			
			loadingHandlesByAssetHandles.Clear();
			loadedHandlesByAssetHandles.Clear();

			isDisposed = true;
		}
	}
}
