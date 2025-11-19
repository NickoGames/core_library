using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Unity.Core.Editor.AssetLoading
{
    public static class AssetReferenceGameObjectExtensions
    {
        /// <summary>
        /// Spawns an instance without using the addressable system.
        /// </summary>
        /// <param name="assetReferenceGameObject"></param>
        /// <param name="parent"></param>
        /// <returns>Created GameObject</returns>
        public static GameObject SpawnInstance(
            this AssetReferenceGameObject assetReferenceGameObject, 
            Transform parent = null)
        {
            return GameObject.Instantiate(
                assetReferenceGameObject.editorAsset.gameObject,
                parent);
        }
        
        /// <summary>
        /// Spawns an instance without using the addressable system.
        /// </summary>
        /// <param name="assetReferenceGameObject"></param>
        /// <param name="position"></param>
        /// <param name="rotation"></param>
        /// <param name="parent"></param>
        /// <returns>Created GameObject</returns>
        public static GameObject SpawnInstance(
            this AssetReferenceGameObject assetReferenceGameObject,
            Vector3 position,
            Quaternion rotation,
            Transform parent = null)
        {
            return GameObject.Instantiate(
                assetReferenceGameObject.editorAsset.gameObject, 
                position, 
                rotation, 
                parent);
        }
    }
}