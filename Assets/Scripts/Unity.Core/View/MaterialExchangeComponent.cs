using Core.Dependency;
using Core.Events;
using Unity.Core.AssetLoading;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Unity.Core.View
{
    /// <summary>
    /// Exchanges <see cref="Material"/> on a <see cref="Renderer"/>.
    /// </summary>
    /// <remarks>
    /// Uses <see cref="IAssetLoader"/> for loading/unloading <see cref="Material"/>.
    /// </remarks>
    public class MaterialExchangeComponent : MonoBehaviour, IViewNode, IRunnableView
    {
        public IMultiRegisterEvent<Material> OnMaterialLoaded => onMaterialLoaded;
        private readonly MultiRegisterEvent<Material> onMaterialLoaded = 
            new MultiRegisterEvent<Material>();

        [SerializeField]
        private Renderer targetRenderer;
        [SerializeField] 
        private AssetReferenceT<Material> exchangeMaterial;

        public Renderer TargetRenderer
        {
            set => targetRenderer = value;
        }

        public AssetReferenceT<Material> ExchangeMaterial
        {

            set
            {
                exchangeMaterial = value;
                Load(exchangeMaterial);
            }
        }

        private IAssetLoader assetLoader;
        
        private AssetHandle currentMaterial;
        private AssetHandle loadingMaterial;
        
        [Construct]
        private void OnConstruct(IAssetLoader assetLoader)
        {
            //targetRenderer.mater

            this.assetLoader = assetLoader;
        }

        /// <inheritdoc />
        public void Run()
        {
	        if (exchangeMaterial.RuntimeKeyIsValid())
	        {
		        Load(exchangeMaterial);
	        }
        }

        private void Load(AssetReferenceT<Material> materialReference)
        {
            loadingMaterial.Dispose();
            loadingMaterial = assetLoader.LoadAsset(materialReference, OnLoaded);
        }

        private void OnLoaded(Material loadedMaterial)
        {
            currentMaterial.Dispose();
            currentMaterial = loadingMaterial;
            loadingMaterial = AssetHandle.Invalid;
            
            targetRenderer.material = loadedMaterial;
            
            onMaterialLoaded.Invoke(loadedMaterial);
        }
        
#if UNITY_EDITOR
        protected void OnValidate()
        {
            ViewNode.ValidateViewNode(this);

            if (targetRenderer == null)
            {
                targetRenderer = GetComponent<Renderer>();
            }
        }
#endif
    }
}