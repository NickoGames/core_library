namespace Unity.Core.AssetLoading
{
	/// <summary>
	/// Provides functionality to release an <see cref="AssetHandle"/>.
	/// </summary>
	/// <remarks>
	/// <see cref="AssetHandle"/>s are provided by an <see cref="IGameObjectProvider"/>.
	/// </remarks>
	public interface IAssetReleaser
    {
		void ReleaseAsset(AssetHandle assetHandle);
    }
}
