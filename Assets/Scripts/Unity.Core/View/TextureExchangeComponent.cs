using Core.Dependency;
using Core.Events;
using Unity.Core.AssetLoading;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Unity.Core.View
{
	/// <summary>
	/// Changes a texture on a referenced <see cref="Material"/> and/or returns loaded <see cref="Texture"/>
	/// </summary>
	public class TextureExchangeComponent : ViewNode, IRunnableView
	{
		/// <summary>
		/// Invoked when a requested texture was loaded
		/// </summary>
		public IMultiRegisterEvent<Texture> OnTextureLoaded => onTextureLoaded;
		private readonly MultiRegisterEvent<Texture> onTextureLoaded =
			new MultiRegisterEvent<Texture>();

		[SerializeField]
		private string targetProperty;

		[SerializeField]
		private Material targetMaterial;
		[SerializeField]
		private AssetReferenceTexture2D exchangeGameObject;

		private IAssetLoader assetLoader;

		private AssetHandle currentTexture;
		private AssetHandle loadingTexture;

		/// <summary>
		/// The target material when a Texture is loaded
		/// </summary>
		public Material TargetMaterial
		{
			set => targetMaterial = value;
		}

		/// <summary>
		/// The target shader property name
		/// </summary>
		public string TargetProperty
		{
			set => targetProperty = value;
		}
		/// <summary>
		/// The Texture Reference to load. Loads upon setting
		/// </summary>
		public AssetReferenceTexture2D ExchangeTextureReference
		{
			set
			{
				exchangeGameObject = value;
				Load(exchangeGameObject);
			}
		}

		[Construct]
		private void OnConstruct(IAssetLoader assetLoader)
		{
			this.assetLoader = assetLoader;
		}

		/// <inheritdoc />
		protected override void OnRun()
		{
			if (exchangeGameObject.RuntimeKeyIsValid())
			{
				Load(exchangeGameObject);
			}
		}

		private void Load(AssetReferenceTexture2D textureReference)
		{
			loadingTexture.Dispose();
			loadingTexture = assetLoader.LoadAsset(textureReference, OnLoaded);
		}

		private void OnLoaded(Texture loadedMaterial)
		{
			currentTexture.Dispose();
			currentTexture = loadingTexture;
			loadingTexture = AssetHandle.Invalid;

			onTextureLoaded.Invoke(loadedMaterial);
		}

		/// <inheritdoc />
		protected override void OnDispose()
		{
			currentTexture.Dispose();
			loadingTexture.Dispose();
		}
	}
}
