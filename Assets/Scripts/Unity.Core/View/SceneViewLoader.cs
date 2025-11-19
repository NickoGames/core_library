using System;
using System.Collections.Generic;
using Core.Dependency;
using Unity.Core.AssetLoading;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;
using ILogger = Core.Logging.ILogger;

namespace Unity.Core.View
{
	/// <inheritdoc cref="ISceneViewLoader"/>
	/// <remarks>
	/// Loaded views get dependencies injected that are available via the given <see cref="DependencyContainer"/>.<br/>
	/// Builds up on Unity's Addressable system.
	/// </remarks>
	public class SceneViewLoader : ISceneViewLoader, IViewReleaser, IDisposable
	{
		private readonly ILogger logger;

		private readonly Dictionary<ViewHandle, ILoadingTask> loadingTasksByViewHandle =
			new Dictionary<ViewHandle, ILoadingTask>();

		private readonly Dictionary<ViewHandle, ILoadingTask> loadedScenesByViewHandle =
			new Dictionary<ViewHandle, ILoadingTask>();

		private readonly Dictionary<ViewHandle, UnloadingTask>
			unloadingTasksByViewHandle = new Dictionary<ViewHandle, UnloadingTask>();

		private readonly Dictionary<ViewHandle, DependencyContainer>
			dependencyContainersByViewHandle = new Dictionary<ViewHandle, DependencyContainer>();

		private bool isDisposed;

		public SceneViewLoader(ILogger logger)
		{
			this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
		}

		/// <inheritdoc />
		public void Dispose()
		{
			loadingTasksByViewHandle.Clear();

			foreach (ILoadingTask loadingTask in loadedScenesByViewHandle.Values)
			{
				try
				{
					loadingTask.Unload(null);
				}
				catch (InvalidOperationException e)
				{
					Console.WriteLine(e);
					throw;
				}
			}
			loadedScenesByViewHandle.Clear();

			unloadingTasksByViewHandle.Clear();

			foreach (DependencyContainer container in dependencyContainersByViewHandle.Values)
			{
				container.Dispose();
			}
			dependencyContainersByViewHandle.Clear();

			isDisposed = true;
		}

		/// <inheritdoc />
		public void ReleaseView(ViewHandle viewHandle)
		{
			if (isDisposed)
			{
				// The view is already unloaded.
				return;
			}

			UnloadSceneView(viewHandle, null);
		}

		/// <inheritdoc />
		public ViewHandle LoadSceneView<TViewInterface>(
			SceneViewReference<TViewInterface> sceneViewReference,
			Action<TViewInterface> onViewLoadedCallback,
			IDependencyResolver dependencyResolver,
			bool activeOnLoad = true) where TViewInterface : class, IView
		{
			if (dependencyResolver == null)
			{
				throw new ArgumentNullException(nameof(dependencyResolver));
			}

			ViewHandle viewHandle = LoadSceneView(sceneViewReference, onViewLoadedCallback, activeOnLoad);

			dependencyContainersByViewHandle[viewHandle] = dependencyResolver.CreateChildContainer();

			return viewHandle;
		}

		public ViewHandle LoadSceneView<TViewInterface>(
			SceneViewReference<TViewInterface> sceneViewReference,
			Action<TViewInterface> onViewLoadedCallback,
			bool activeOnLoad = true)
			where TViewInterface : class, IView
		{
			if (sceneViewReference == null)
			{
				throw new ArgumentNullException(nameof(sceneViewReference));
			}

			if (onViewLoadedCallback == null)
			{
				throw new ArgumentNullException(nameof(onViewLoadedCallback));
			}

			if (isDisposed)
			{
				throw new ObjectDisposedException(nameof(SceneViewLoader));
			}

			var viewHandle = ViewHandle.New(this);

			// note: Using SceneViewReference.LoadSceneAsync instead of Addressables.LoadSceneAsync limits the number of scenes,
			//       that can be loaded at the same time, per SceneViewReference to 1.
			//       If this is changed, also all SceneViewReference.UnLoadScene calls must be changed.
			// TODO: scenes should always be loaded with activeOnLoad = false and be activated before onViewLoadedCallback is triggered
			//       this way it can be avoided that scenes, which are requested to be unloaded before loading has finished, are enabled just for the unloading process
			AsyncOperationHandle<TViewInterface> loadingHandle =
				sceneViewReference.LoadSceneAsync(LoadSceneMode.Additive, activeOnLoad);
			loadingHandle.Completed += handle => OnSceneLoaded(
				                           viewHandle,
				                           handle,
				                           sceneViewReference,
				                           onViewLoadedCallback);

			// TODO: The LoadingTask creates avoidable garbage, so does the above lambda expression.
			loadingTasksByViewHandle.Add(
				viewHandle,
				new LoadingTask<TViewInterface>(loadingHandle, sceneViewReference, logger));

			return viewHandle;
		}

		public void UnloadSceneView(ViewHandle viewHandle, Action onViewUnloadedCallback)
		{
			if (isDisposed)
			{
				throw new ObjectDisposedException(nameof(SceneViewLoader));
			}

			if (unloadingTasksByViewHandle.ContainsKey(viewHandle))
			{
				throw new InvalidOperationException($"Unloading was already scheduled for {viewHandle}.");
			}

			if (loadedScenesByViewHandle.TryGetValue(viewHandle, out ILoadingTask loadingTask))
			{
				_ = loadedScenesByViewHandle.Remove(viewHandle);

				// TODO: before the unloading process is started, the scene should be deactivated

				// TODO: The garbage from this lambda expression is avoidable.
				loadingTask.Unload(() => OnSceneUnloaded(viewHandle, onViewUnloadedCallback));
			}
			else if (!loadingTasksByViewHandle.TryGetValue(viewHandle, out loadingTask))
			{
				throw new InvalidOperationException($"{viewHandle} is unknown. Already unloaded?");
			}

			unloadingTasksByViewHandle.Add(viewHandle, new UnloadingTask(onViewUnloadedCallback));
		}

		private void OnSceneLoaded<TViewInterface>(
			ViewHandle viewHandle,
			AsyncOperationHandle<TViewInterface> loadingHandle,
			SceneViewReference<TViewInterface> sceneViewReference,
			Action<TViewInterface> onViewLoadedCallback) where TViewInterface : class, IView
		{
			if (isDisposed)
			{
				_ = sceneViewReference.UnLoadScene();
				return;
			}

			if (!loadingTasksByViewHandle.TryGetValue(viewHandle, out ILoadingTask loadingTask))
			{
				logger.Error?.Log($"Could not find {nameof(ILoadingTask)} for {sceneViewReference} {viewHandle}.");
				return;
			}

			bool removed = loadingTasksByViewHandle.Remove(viewHandle);
			Debug.Assert(removed);

			if (loadingHandle.Status != AsyncOperationStatus.Succeeded)
			{
				logger.Error?.Log($"'{loadingHandle.Status}' to load '{sceneViewReference}'");
				return;
			}

			if (unloadingTasksByViewHandle.TryGetValue(viewHandle, out UnloadingTask unloadingTask))
			{
				AsyncOperationHandle<TViewInterface> unloadingHandle = sceneViewReference.UnLoadScene();

				// Don't use  ILoadingTask.Unload, because the view is never initialized properly.
				unloadingHandle.Completed += _ => OnSceneUnloaded(
					                             viewHandle,
					                             unloadingTask.OnViewUnloadedCallback);
				return;
			}

			TViewInterface view = loadingHandle.Result;

			try
			{
				if (!dependencyContainersByViewHandle.TryGetValue(
					    viewHandle,
					    out DependencyContainer dependencyContainer))
				{
					dependencyContainer = new DependencyContainer();
					dependencyContainersByViewHandle.Add(viewHandle, dependencyContainer);
				}

				dependencyContainer.Bind<IGameObjectViewProvider>().To<GameObjectViewLoader>();
				dependencyContainer.Bind<IGameObjectProvider>().To<GameObjectLoader>();
				dependencyContainer.Bind<IAssetLoader>().To<AssetLoader>();

				dependencyContainer.Inject(view);
			}
			catch (Exception e)
			{
				logger.Exception?.LogException(e);
			}

			try
			{
				// ReSharper disable once HeapView.PossibleBoxingAllocation - Reason: Views are reference types.
				// ReSharper disable once SuspiciousTypeConversion.Global - Reason: Implementations are expected to be in other assemblies.
				if (view is IRunnableView runnableView)
				{
					runnableView.Run();
				}
			}
			catch (Exception e)
			{
				logger.Exception?.LogException(e);
			}

			loadedScenesByViewHandle.Add(viewHandle, loadingTask);

			onViewLoadedCallback?.Invoke(view);
		}

		private void OnSceneUnloaded(
			ViewHandle viewHandle,
			Action onViewUnloadedCallback)
		{
			if (isDisposed)
			{
				return;
			}

			bool removed = unloadingTasksByViewHandle.Remove(viewHandle);
			Debug.Assert(removed);

			if (dependencyContainersByViewHandle.TryGetValue(
				viewHandle,
				out DependencyContainer viewDependencyContainer))
			{
				_ = dependencyContainersByViewHandle.Remove(viewHandle);

				try
				{
					viewDependencyContainer.Dispose();
				}
				catch (Exception e)
				{
					logger.Exception?.LogException(e);
				}
			}

			onViewUnloadedCallback?.Invoke();
		}

		private interface ILoadingTask
		{
			void Unload(Action onViewUnloadedCallback);
		}

		private class LoadingTask<TViewInterface> : ILoadingTask where TViewInterface : class, IView
		{
			private readonly AsyncOperationHandle<TViewInterface> loadingHandle;
			private readonly SceneViewReference<TViewInterface> sceneViewReference;
			private readonly ILogger logger;

			public LoadingTask(
				AsyncOperationHandle<TViewInterface> loadingHandle,
				SceneViewReference<TViewInterface> sceneViewReference,
				ILogger logger)
			{
				this.loadingHandle = loadingHandle;
				this.sceneViewReference = sceneViewReference;
				this.logger = logger;
			}

			/// <summary>
			/// Unloads an already loaded scene
			/// </summary>
			/// <param name="onViewUnloadedCallback"></param>
			public void Unload(Action onViewUnloadedCallback)
			{
				if (loadingHandle.Status != AsyncOperationStatus.Succeeded)
				{
					throw new InvalidOperationException($"{nameof(AsyncOperationStatus)} is {loadingHandle.Status}");
				}

				try
				{
					TViewInterface view = loadingHandle.Result;
					if (view is IDisposable disposableView)
					{
						disposableView.Dispose();
					}
				}
				catch (Exception e)
				{
					logger.Exception?.LogException(e);
				}

				try
				{
					AsyncOperationHandle<TViewInterface> unloadingHandle = sceneViewReference.UnLoadScene();
					unloadingHandle.Completed += _ => onViewUnloadedCallback?.Invoke();
				}
				catch (Exception e)
				{
					throw new InvalidOperationException($"{nameof(Addressables.UnloadSceneAsync)} failed", e);
				}
			}
		}

		private readonly struct UnloadingTask
		{
			public Action OnViewUnloadedCallback { get; }

			public UnloadingTask(Action onViewUnloadedCallback)
			{
				OnViewUnloadedCallback = onViewUnloadedCallback;
			}
		}
	}
}
