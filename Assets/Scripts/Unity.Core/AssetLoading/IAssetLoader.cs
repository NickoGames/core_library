using System;
using UnityEngine.AddressableAssets;
using Object = UnityEngine.Object;

namespace Unity.Core.AssetLoading
{
	/// <summary>
	/// Provides functionality to asynchronously load assets into memory and a comfortable way to release them.
	/// </summary>
	public interface IAssetLoader
	{
		/// <summary>
		/// Asynchronously loads an asset into memory.<br/>
		/// Use <see cref="AssetHandle.Dispose"/> to unload the requested instance. This can happen at any time, even if the requested asset has not been provided yet.<br/>
		/// </summary>
		/// <remarks>
		/// A loaded asset will only be unloaded, when the last <see cref="AssetHandle"/> referring to it is disposed.
		/// </remarks>
		/// <param name="assetReference">Reference to the requested asset.</param>
		/// <param name="onAssetLoadedCallback">Called when the view is ready to be used.</param>
		/// <exception cref="ArgumentNullException">Thrown when any parameter is <c>null</c>.</exception>
		/// <exception cref="InvalidOperationException">Thrown when request could not be performed. A possible reason is an invalid <see cref="assetReference"/>.</exception>
		AssetHandle LoadAsset<TAsset>(
			AssetReferenceT<TAsset> assetReference,
			Action<TAsset> onAssetLoadedCallback) where TAsset : Object;
	}
}
