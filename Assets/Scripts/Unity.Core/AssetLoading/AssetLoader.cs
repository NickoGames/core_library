using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using ILogger = Core.Logging.ILogger;
using Object = UnityEngine.Object;

namespace Unity.Core.AssetLoading
{
	/// <summary>
	/// Provides assets by loading the referenced asset into memory with the first call.<br/>
	/// The loaded asset will be unloaded from memory when the all assets from its
	/// asset pack have been released.
	/// </summary>
	/// <remarks>
	/// Builds up on Unity's Addressable system.
	/// </remarks>
	public class AssetLoader : IAssetLoader, IDisposable
	{
		private readonly Dictionary<Type, ITypedAssetLoader> typedAssetLoaderByAssetType = new();
		
		private readonly ILogger logger;
		
		private const string InitiateLoadingErrorMessage = "Failed to initiate asset loading.";
		
		private bool isDisposed;

		public AssetLoader(ILogger logger)
		{
			this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
		}

		/// <inheritdoc />
		public void Dispose()
		{
			if (isDisposed)
			{
				return;
			}

			isDisposed = true;

			foreach (ITypedAssetLoader typedAssetLoader in typedAssetLoaderByAssetType.Values)
			{
				typedAssetLoader.Dispose();
			}
			typedAssetLoaderByAssetType.Clear();
		}

		/// <inheritdoc />
		public AssetHandle LoadAsset<TAsset>(
			AssetReferenceT<TAsset> assetReference, 
			Action<TAsset> onAssetLoadedCallback) where TAsset : Object
		{
			if (assetReference == null)
			{
				throw new ArgumentNullException(nameof(assetReference));
			}

			if (onAssetLoadedCallback == null)
			{
				throw new ArgumentNullException(nameof(onAssetLoadedCallback));
			}

			if (isDisposed)
			{
				throw new ObjectDisposedException(nameof(AssetLoader));
			}
			
			TypedAssetLoader<TAsset> typedAssetLoader = AccessTypedViewLoader<TAsset>();

			return typedAssetLoader.LoadAsset(
				assetReference,
				onAssetLoadedCallback);
		}
		
		private void ReleaseInternal<TAsset>(AsyncOperationHandle<TAsset> loadingHandle)
			where TAsset : Object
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
		
		private TypedAssetLoader<TAsset> AccessTypedViewLoader<TAsset>() where TAsset : Object
		{
			TypedAssetLoader<TAsset> typedViewLoader;
			if (typedAssetLoaderByAssetType.TryGetValue(typeof(TAsset), out ITypedAssetLoader assetLoader))
			{
				typedViewLoader = (TypedAssetLoader<TAsset>)assetLoader;
			}
			else
			{
				typedViewLoader = new TypedAssetLoader<TAsset>(this);
				typedAssetLoaderByAssetType.Add(typeof(TAsset), typedViewLoader);
			}

			return typedViewLoader;
		}

		private interface ITypedAssetLoader : IDisposable { }

		private class TypedAssetLoader<TAsset> : ITypedAssetLoader, IAssetReleaser 
			where TAsset : Object
		{
			private readonly AssetLoader owner;

			private readonly Dictionary<AssetHandle, AsyncOperationHandle<TAsset>> loadingHandlesByAssetHandles = new();

			private readonly Dictionary<AssetHandle, AsyncOperationHandle<TAsset>> loadedHandlesByAssetHandles = new();
			
			private bool isDisposed;
			
			public TypedAssetLoader(AssetLoader owner)
			{
				this.owner = owner ?? throw new ArgumentNullException(nameof(owner));
			}

			public AssetHandle LoadAsset(
				AssetReferenceT<TAsset> assetReference,
				Action<TAsset> onAssetLoadedCallback)
			{
				if (isDisposed)
				{
					throw new ObjectDisposedException(nameof(TypedAssetLoader<TAsset>));
				}
				
				var assetHandle = AssetHandle.New(this);

				try
				{
					AsyncOperationHandle<TAsset> loadingHandle = Addressables.LoadAssetAsync<TAsset>(assetReference);
					loadingHandle.Completed += handle => OnAssetLoadingComplete(handle, assetHandle, onAssetLoadedCallback);
					loadingHandlesByAssetHandles.Add(assetHandle, loadingHandle);
				}
				catch (Exception e)
				{
					throw new InvalidOperationException(InitiateLoadingErrorMessage, e);
				}

				return assetHandle;
			}

			private void OnAssetLoadingComplete(
				AsyncOperationHandle<TAsset> loadingHandle, 
				AssetHandle assetHandle, 
				Action<TAsset> onAssetLoadedCallback)
			{
				if (!loadingHandlesByAssetHandles.TryGetValue(
					assetHandle,
					out AsyncOperationHandle<TAsset> loadedHandle))
				{
					// AssetHandle has already been disposed.
					owner.ReleaseInternal(loadingHandle);
					return;
				}

				Debug.Assert(loadedHandle.Equals(loadingHandle));

				bool removed = loadingHandlesByAssetHandles.Remove(assetHandle);
				Debug.Assert(removed);

				loadedHandlesByAssetHandles.Add(assetHandle, loadedHandle);

				TAsset asset = loadingHandle.Result;
				if (asset == null)
				{
					throw new InvalidOperationException(
						$"Failed to instantiate {loadingHandle} of {typeof(TAsset).Name}.");
				}
				
				onAssetLoadedCallback?.Invoke(asset);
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
					// OnAssetLoadingComplete will now take care when loaded eventually.
					return;
				}

				if (!loadedHandlesByAssetHandles.TryGetValue(
					assetHandle,
					out AsyncOperationHandle<TAsset> loadedHandle))
				{
					// Asset has already been disposed.
					return;
				}

				bool removed = loadedHandlesByAssetHandles.Remove(assetHandle);
				Debug.Assert(removed);

				owner.ReleaseInternal(loadedHandle);
			}
			
			/// <inheritdoc />
			public void Dispose()
			{
				if (isDisposed)
				{
					return;
				}

				isDisposed = true;

				foreach (AsyncOperationHandle<TAsset> loadedHandle in loadedHandlesByAssetHandles.Values)
				{
					owner.ReleaseInternal(loadedHandle);
				}
			
				loadingHandlesByAssetHandles.Clear();
				loadedHandlesByAssetHandles.Clear();
			}
		}
	}
}