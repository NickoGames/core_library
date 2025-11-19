using UnityEditor;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Unity.Core.AssetLoading
{
	/// <summary>
	/// A reference to a <see cref="TComponent"/> <see cref="Component"/> on an <see cref="Addressables"/> prefab.
	/// </summary>
	/// <remarks>
	/// Don't forget to add <see cref="System.SerializableAttribute"/> to an inherited class.
	/// </remarks>
	/// <typeparam name="TComponent">The type of the referenced component.</typeparam>
	// TODO: Make this implementation not relying on handle tracking anymore. It's too expensive.
	public abstract class ComponentReference<TComponent> : AssetReference
	{
		protected ComponentReference(string guid) : base(guid) { }

		/// <summary>
		/// Asynchronously instantiates the referenced asset and provides access to an attached view <see cref="Component"/>.
		/// </summary>
		/// <param name="position">Position of the instantiated object.</param>
		/// <param name="rotation">Rotation of the instantiated object.</param>
		/// <param name="parent">The parent of the instantiated object.</param>
		public new AsyncOperationHandle<TComponent> InstantiateAsync(
			Vector3 position,
			Quaternion rotation,
			Transform parent = null)
		{
			return Addressables.ResourceManager.CreateChainOperation(
				Addressables.InstantiateAsync(RuntimeKey, position, rotation, parent, true),
				OnGameObjectInstantiated);
		}

		/// <summary>
		/// Asynchronously instantiates the referenced asset and provides access to an attached view <see cref="Component"/>.
		/// </summary>
		/// <param name="parent">The parent of the instantiated object.</param>
		/// <param name="instantiateInWorldSpace">Option to retain world space when instantiated with a parent.</param>
		public new AsyncOperationHandle<TComponent> InstantiateAsync(
			Transform parent = null,
			bool instantiateInWorldSpace = false)
		{
			return Addressables.ResourceManager.CreateChainOperation(
				Addressables.InstantiateAsync(RuntimeKey, parent, instantiateInWorldSpace, true),
				OnGameObjectInstantiated);
		}
		
		// TODO: Does this actually make sense? The ViewReference was implemented to instantiate prefabs in the first place.
		/// <inheritdoc cref="AssetReference.LoadAssetAsync{T}"/>
		public AsyncOperationHandle<TComponent> LoadAssetAsync()
		{
			return Addressables.ResourceManager.CreateChainOperation(
				base.LoadAssetAsync<GameObject>(),
				OnGameObjectInstantiated);
		}

		public override bool ValidateAsset(Object obj)
		{
			var go = obj as GameObject;
			return go != null && go.GetComponent<TComponent>() != null;
		}

		public override bool ValidateAsset(string path)
		{
#if UNITY_EDITOR

			//this load can be expensive...
			var go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
			return go != null && go.GetComponent<TComponent>() != null;
#else
            return false;
#endif
		}

		public static bool ReleaseInstance(AsyncOperationHandle<TComponent> op)
		{
			// Release the instance
			var component = op.Result as Component;
			bool instanceReleased = component != null && Addressables.ReleaseInstance(component.gameObject);

			// Release the handle
			Addressables.Release(op);
			
			return instanceReleased;
		}

		private AsyncOperationHandle<TComponent> OnGameObjectInstantiated(AsyncOperationHandle<GameObject> handle)
		{
			var comp = handle.Result.GetComponent<TComponent>();
			return Addressables.ResourceManager.CreateCompletedOperation(comp, string.Empty);
		}
	}
}