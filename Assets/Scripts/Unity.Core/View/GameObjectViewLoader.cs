using System;
using System.Collections.Generic;
using Core.Dependency;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using ILogger = Core.Logging.ILogger;
using Object = UnityEngine.Object;

namespace Unity.Core.View
{
	/// <summary>
	/// Provides view instances by loading the referenced asset (and all of its dependencies) into memory with the first call.<br/>
	/// The loaded asset (and any dependencies that are not used anymore) will be unloaded from memory when the last created instance is returned.
	/// </summary>
	/// <remarks>
	/// Loaded views get dependencies injected that are available via the given <see cref="DependencyContainer"/>.<br/>
	/// Builds up on Unity's Addressable system.
	/// </remarks>
	public class GameObjectViewLoader : IGameObjectViewProvider, IDisposable
	{
		private readonly Dictionary<Type, ITypedViewLoader> typedViewLoadersByViewType = new();

		private readonly IDependencyResolver dependencyResolver;
		private readonly ILogger logger;

		private const string InitiateLoadingErrorMessage = "Failed to initiate view loading.";

		private bool isDisposed;

		public GameObjectViewLoader(IDependencyResolver dependencyResolver, ILogger logger)
		{
			this.dependencyResolver = dependencyResolver ?? throw new ArgumentNullException(nameof(dependencyResolver));
			this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
		}

		/// <inheritdoc />
		public void Dispose()
		{
			if (isDisposed)
			{
				return;
			}

			foreach (ITypedViewLoader typedViewLoader in typedViewLoadersByViewType.Values)
			{
				typedViewLoader.Dispose();
			}
			typedViewLoadersByViewType.Clear();

			isDisposed = true;
		}

		/// <inheritdoc />
		public ViewHandle RequestView<TViewInterface>(
			PrefabViewReference<TViewInterface> viewReference,
			Action<TViewInterface> onViewLoadedCallback,
			Transform parent,
			bool instantiateInWorldSpace) where TViewInterface : class, IView
		{
			if (viewReference == null)
			{
				throw new ArgumentNullException(nameof(viewReference));
			}

			if (onViewLoadedCallback == null)
			{
				throw new ArgumentNullException(nameof(onViewLoadedCallback));
			}

			if (isDisposed)
			{
				throw new ObjectDisposedException(nameof(GameObjectViewLoader));
			}

			TypedViewLoader<TViewInterface> typedViewLoader = AccessTypedViewLoader<TViewInterface>();

			return typedViewLoader.RequestViewAsync(
				viewReference,
				onViewLoadedCallback,
				parent,
				instantiateInWorldSpace);
		}

		/// <inheritdoc />
		public ViewHandle RequestView<TViewInterface>(
			PrefabViewReference<TViewInterface> viewReference,
			Action<TViewInterface> onViewLoadedCallback,
			Vector3 position,
			Quaternion rotation,
			Transform parent) where TViewInterface : class, IView
		{
			if (viewReference == null)
			{
				throw new ArgumentNullException(nameof(viewReference));
			}

			if (onViewLoadedCallback == null)
			{
				throw new ArgumentNullException(nameof(onViewLoadedCallback));
			}

			if (isDisposed)
			{
				throw new ObjectDisposedException(nameof(GameObjectViewLoader));
			}

			TypedViewLoader<TViewInterface> typedViewLoader = AccessTypedViewLoader<TViewInterface>();

			return typedViewLoader.RequestViewAsync(
				viewReference,
				onViewLoadedCallback,
				position,
				rotation,
				parent);
		}

		private void ReleaseInternal<TViewInterface>(AsyncOperationHandle<TViewInterface> loadingHandle, bool disposeView)
			where TViewInterface : IView
		{
			try
			{
				TViewInterface view = loadingHandle.Result;
				if (view == null)
				{
					// ReSharper disable once ExpressionIsAlwaysNull - Reason: Unity Objects override the == operator, but the ?- operator still works.
					// ReSharper disable once ConstantConditionalAccessQualifier
					logger.Error?.Log($"Cannot release {view?.GetType().Name} instance. It's already destroyed.");
					return;
				}

				if (disposeView && view is IDisposable disposableView)
				{
					disposableView.Dispose();
				}
				
				if (!PrefabViewReference<TViewInterface>.ReleaseInstance(loadingHandle))
				{
					logger.Error?.Log($"Failed to release {view.GetType().Name} instance. Trying to destroy it.");

					if (view is Component componentView)
					{
						Object.Destroy(componentView.gameObject);
					}
				}
			}
			catch (Exception e)
			{
				logger.Exception?.LogException(e);
			}
		}

		private TypedViewLoader<TViewInterface> AccessTypedViewLoader<TViewInterface>() where TViewInterface : class, IView
		{
			TypedViewLoader<TViewInterface> typedViewLoader;
			if (typedViewLoadersByViewType.TryGetValue(typeof(TViewInterface), out ITypedViewLoader viewLoader))
			{
				typedViewLoader = (TypedViewLoader<TViewInterface>)viewLoader;
			}
			else
			{
				typedViewLoader = new TypedViewLoader<TViewInterface>(this, dependencyResolver, logger);
				typedViewLoadersByViewType.Add(typeof(TViewInterface), typedViewLoader);
			}

			return typedViewLoader;
		}

		private interface ITypedViewLoader : IDisposable { }

		/// <summary>
		/// Provides view instances of a single type only. Required for type safe implementation of <see cref="GameObjectViewLoader"/>.
		/// </summary>
		private class TypedViewLoader<TViewInterface> : ITypedViewLoader, IViewReleaser
			where TViewInterface : class, IView
		{
			private readonly IDependencyResolver dependencyResolver;
			private readonly GameObjectViewLoader owner;
			private readonly ILogger logger;

			private readonly Dictionary<ViewHandle, AsyncOperationHandle<TViewInterface>> loadingHandlesByViewHandles =
				new Dictionary<ViewHandle, AsyncOperationHandle<TViewInterface>>();

			private readonly Dictionary<ViewHandle, AsyncOperationHandle<TViewInterface>> loadedHandlesByViewHandles =
				new Dictionary<ViewHandle, AsyncOperationHandle<TViewInterface>>();

			private bool isDisposed;

			public TypedViewLoader(GameObjectViewLoader owner, IDependencyResolver dependencyContainer, ILogger logger)
			{
				this.owner = owner ?? throw new ArgumentNullException(nameof(owner));
				this.dependencyResolver = dependencyContainer ?? throw new ArgumentNullException(nameof(dependencyContainer));
				this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
			}

			public ViewHandle RequestViewAsync(
				PrefabViewReference<TViewInterface> viewReference,
				Action<TViewInterface> onViewLoadedCallback,
				Transform parent,
				bool instantiateInWorldSpace)
			{
				if (isDisposed)
				{
					throw new ObjectDisposedException(nameof(TypedViewLoader<TViewInterface>));
				}

				var viewHandle = ViewHandle.New(this);

				try
				{
					// note: Handle tracking is disabled to improve performance.
					AsyncOperationHandle<TViewInterface> loadingHandle = 
						viewReference.InstantiateAsync(parent, instantiateInWorldSpace);
					loadingHandle.Completed += handle => OnInstantiated(handle, viewHandle, onViewLoadedCallback);
					loadingHandlesByViewHandles.Add(viewHandle, loadingHandle);
				}
				catch (Exception e)
				{
					throw new InvalidOperationException(InitiateLoadingErrorMessage, e);
				}

				return viewHandle;
			}

			public ViewHandle RequestViewAsync(
				PrefabViewReference<TViewInterface> viewReference,
				Action<TViewInterface> onViewLoadedCallback,
				Vector3 position,
				Quaternion rotation,
				Transform parent = null)
			{
				if (isDisposed)
				{
					throw new ObjectDisposedException(nameof(TypedViewLoader<TViewInterface>));
				}

				var viewHandle = ViewHandle.New(this);

				try
				{
					// note: Handle tracking is disabled to improve performance.
					AsyncOperationHandle<TViewInterface> loadingHandle = viewReference.InstantiateAsync(
						position,
						rotation,
						parent);
					loadingHandle.Completed += handle => OnInstantiated(handle, viewHandle, onViewLoadedCallback);
					loadingHandlesByViewHandles.Add(viewHandle, loadingHandle);
				}
				catch (Exception e)
				{
					throw new InvalidOperationException(InitiateLoadingErrorMessage, e);
				}

				return viewHandle;
			}

			private void OnInstantiated(
				AsyncOperationHandle<TViewInterface> loadingHandle,
				ViewHandle viewHandle,
				Action<TViewInterface> onViewLoadedCallback)
			{
				if (!loadingHandlesByViewHandles.TryGetValue(
					    viewHandle,
					    out AsyncOperationHandle<TViewInterface> loadedHandle))
				{
					// ViewHandle has already been disposed.
					owner.ReleaseInternal(loadingHandle, false);
					return;
				}

				Debug.Assert(loadedHandle.Equals(loadingHandle));

				bool removed = loadingHandlesByViewHandles.Remove(viewHandle);
				Debug.Assert(removed);

				loadedHandlesByViewHandles.Add(viewHandle, loadedHandle);

				TViewInterface view = loadingHandle.Result;
				if (view == null)
				{
					throw new InvalidOperationException(
						$"Failed to instantiate {loadingHandle} of {typeof(TViewInterface).Name}.");
				}

				try
				{
					dependencyResolver.Inject(view);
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

				// TODO: Add feature spawn views disabled and enable it right before it is handed out, if requested.
				//       This way it can be avoided that views, which are requested to be unloaded before loading has finished, are enabled just for the unloading process
				onViewLoadedCallback?.Invoke(view);
			}

			public void ReleaseView(ViewHandle viewHandle)
			{
				if (isDisposed)
				{
					// This is called by ViewHandle.Dispose and should not create an exception.
					// The ViewHandle is already disposed when this instance is already dispose.
					return;
				}

				if (loadingHandlesByViewHandles.Remove(viewHandle))
				{
					// Loading not finished yet
					// OnInstantiated will now take care when loaded eventually.
					return;
				}

				if (!loadedHandlesByViewHandles.TryGetValue(
					    viewHandle,
					    out AsyncOperationHandle<TViewInterface> loadedHandle))
				{
					// View has already been disposed.
					return;
				}

				bool removed = loadedHandlesByViewHandles.Remove(viewHandle);
				Debug.Assert(removed);

				owner.ReleaseInternal(loadedHandle, true);
			}

			/// <inheritdoc />
			public void Dispose()
			{
				if (isDisposed)
				{
					return;
				}

				foreach (AsyncOperationHandle<TViewInterface> loadedHandle in loadedHandlesByViewHandles.Values)
				{
					owner.ReleaseInternal(loadedHandle, true);
				}

				loadingHandlesByViewHandles.Clear();
				loadedHandlesByViewHandles.Clear();

				isDisposed = true;
			}
		}
	}
}
