using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

#if UNITY_EDITOR

using UnityEditor;
using UnityEditor.SceneManagement;

#endif

namespace Unity.Core.View
{
	/// <summary>
	/// A reference to a <see cref="TViewInterface"/> <see cref="Component"/> on a root <see cref="GameObject"/> in an <see cref="Addressables"/> <see cref="Scene"/>.
	/// </summary>
	/// <remarks>
	/// Don't forget to add <see cref="SerializableAttribute"/> to an inherited class.
	/// Each <see cref="SceneViewReference{T}"/> can only be loaded once at a time.
	/// </remarks>
	/// <typeparam name="TViewInterface">The type of the referenced view.</typeparam>
	public abstract class SceneViewReference<TViewInterface> : AssetReference where TViewInterface : class, IView
	{
		protected SceneViewReference(string guid) : base(guid) { }

		/// <inheritdoc cref="AssetReference.LoadAssetAsync{T}"/>
		public new AsyncOperationHandle<TViewInterface> LoadSceneAsync(
			LoadSceneMode loadSceneMode = LoadSceneMode.Single,
			bool activeOnLoad = true,
			int priority = 100)
		{
			return Addressables.ResourceManager.CreateChainOperation(
				base.LoadSceneAsync(loadSceneMode, activeOnLoad, priority),
				OnSceneLoaded);
		}

		public new AsyncOperationHandle<TViewInterface> UnLoadScene()
		{
			return Addressables.ResourceManager.CreateChainOperation(
				base.UnLoadScene(),
				OnSceneUnloaded);
		}

		public override bool ValidateAsset(Object obj)
		{
			return false;
		}

		public override bool ValidateAsset(string path)
		{
#if UNITY_EDITOR
			//this load can be expensive...
			var sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(path);
			if (sceneAsset == null)
			{
				return false;
			}

			string scenePath = AssetDatabase.GetAssetPath(sceneAsset);

			for (int sceneIndex = 0; sceneIndex < SceneManager.sceneCount; sceneIndex++)
			{
				Scene openScene = SceneManager.GetSceneAt(sceneIndex);
				if (openScene.path == scenePath)
				{
					bool needsLoading = !openScene.isLoaded;
					if (needsLoading)
					{
						openScene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);
					}

					bool containsView = ContainsView(openScene);

					if (needsLoading)
					{
						EditorSceneManager.CloseScene(openScene, false);
					}

					return containsView;
				}
			}

			Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);
			bool viewFound = ContainsView(scene);
			EditorSceneManager.CloseScene(scene, true);

			return viewFound;
#else
            return false;
#endif
		}

		private static bool ContainsView(Scene scene)
		{
			return TryGetView(scene, out _);
		}

		private static bool TryGetView(Scene scene, out TViewInterface view)
		{
			foreach (GameObject rootGameObject in scene.GetRootGameObjects())
			{
				if (rootGameObject.TryGetComponent(out view))
				{
					return true;
				}
			}

			view = null;
			return false;
		}

		private AsyncOperationHandle<TViewInterface> OnSceneLoaded(AsyncOperationHandle<SceneInstance> handle)
		{
			Scene scene = handle.Result.Scene;

			if (!TryGetView(scene, out var view))
			{
				throw new InvalidOperationException(
					$"Scene {scene.name} does not contain {typeof(TViewInterface).Name}.");
			}

			return Addressables.ResourceManager.CreateCompletedOperation(view, string.Empty);
		}

		private AsyncOperationHandle<TViewInterface> OnSceneUnloaded(AsyncOperationHandle<SceneInstance> handle)
		{
			ReleaseAsset();

			return Addressables.ResourceManager.CreateCompletedOperation((TViewInterface) null, string.Empty);
		}
	}
}
