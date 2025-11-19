using System;
using System.Collections.Generic;
using System.Linq;
using Core.Dependency;
using UnityEngine;
using ILogger = Core.Logging.ILogger;

namespace Unity.Core.View
{
	/// <summary>
	/// Part of a view that is automatically constructed when loaded or wired.<br/>
	/// Can also be used to set up hierarchical views by wiring them as <see cref="children"/>.
	/// </summary>
	/// <remarks>
	/// Has a <see cref="DoUpdate"/> method, but does not derive from <see cref="IUpdateableView"/>.<br/>
	/// Derive from <see cref="IUpdateableView"/> to enable hierarchical view updates.
	/// </remarks>
	public abstract class ViewNode
		: MonoBehaviour,
		  IViewNode,
		  IDisposable
#if UNITY_EDITOR
		  ,

		  // This is only required in the editor, to fix broken child references.
		  ISerializationCallbackReceiver
#endif
	{
		protected ILogger Logger { get; private set; }

		private IGameObjectViewProvider ViewProvider { get; set; }

		/// <summary>
		/// Children will be constructed, when the parent is constructed.<br/>
		/// <see cref="IUpdateableView"/> children will be updated, iff the derived view and each parent in hierarchy derives from <see cref="IUpdateableView"/>.
		/// </summary>	
		[SerializeField]
		[Tooltip(
			"Children get constructed. They also get updated if all parent views in hierarchy implement IUpdateableView.")]
		private List<Component> children = new();
		private IEnumerable<IViewNode> Children => children.Cast<IViewNode>();

		private bool isConstructed;
		private bool isDisposed;

		private readonly List<IUpdateableView> updateableChildren = new();
		private readonly List<ViewHandle> viewHandles = new();

		/// <summary>
		/// Called when provided by a <see cref="IGameObjectViewProvider"/>.<br/>
		/// </summary>
		[Construct]
		private IEnumerable<IViewNode> Construct(IGameObjectViewProvider viewProvider, ILogger logger)
		{
			if (isConstructed)
			{
				throw new InvalidOperationException($"{gameObject.name} has already been constructed!");
			}

			isConstructed = true;

			ViewProvider = viewProvider;
			Logger = logger;

			foreach (IViewNode childNode in Children)
			{
				// ReSharper disable once HeapView.PossibleBoxingAllocation - Reason: Views are MonoBehaviours.
				// ReSharper disable once SuspiciousTypeConversion.Global - Reason: Implementations are expected to be in other assemblies.
				if (childNode is IUpdateableView updateableView)
				{
					updateableChildren.Add(updateableView);
				}
			}

			return Children;
		}

		/// <summary>
		/// Called when released by a <see cref="IGameObjectViewProvider"/>.<br/>
		/// </summary>
		public void Dispose()
		{
			if (isDisposed)
			{
				return;
			}

			if (!isConstructed)
			{
				return;
			}

			foreach (Component child in children)
			{
				if (child is IDisposable disposableChild)
				{
					disposableChild.Dispose();
				}
			}
			children.Clear();

			foreach (ViewHandle viewHandle in viewHandles)
			{
				viewHandle.Dispose();
			}
			viewHandles.Clear();

			try
			{
				OnDispose();
			}
			catch (Exception e)
			{
				Logger.Exception?.LogException(e);
			}

			isDisposed = true;
		}

		/// <summary>
		/// Function invoked after construction.
		/// </summary>
		/// <remarks>
		/// Will only be invoked if each derived view in hierarchy implement <see cref="IRunnableView"/>.
		/// </remarks>
		public void Run()
		{
			if (isDisposed)
			{
				return;
			}

			if (!isConstructed)
			{
				throw new InvalidOperationException($"{gameObject.name} has not been constructed!");
			}

			try
			{
				OnRun();
			}
			catch (Exception e)
			{
				Logger.Exception?.LogException(e);
			}

			foreach (IViewNode childNode in Children)
			{
				// ReSharper disable once HeapView.PossibleBoxingAllocation - Reason: Views are MonoBehaviours.
				// ReSharper disable once SuspiciousTypeConversion.Global - Reason: Implementations are expected to be in other assemblies.
				if (childNode is IRunnableView runnableView)
				{
					runnableView.Run();
				}
			}
		}

		/// <summary>
		/// Substitute for Unity Start.
		/// </summary>
		/// <remarks>
		/// Is only called if derived view and all its parents derive from <see cref="IRunnableView"/>.
		/// </remarks>
		protected virtual void OnRun() { }

		/// <summary>
		/// Regular update function.
		/// </summary>
		/// <remarks>
		/// Will only be invoked if each derived view in hierarchy implement <see cref="IUpdateableView"/>.
		/// </remarks>
		public void DoUpdate(TimeSpan deltaTime)
		{
			if (isDisposed)
			{
				return;
			}

			OnUpdate(deltaTime);

			foreach (IUpdateableView updateableChild in updateableChildren)
			{
				updateableChild.DoUpdate(deltaTime);
			}
		}

		/// <summary>
		/// Substitute for Unity Update.
		/// </summary>
		/// <remarks>
		/// Is only called if derived view and all its parents derive from <see cref="IUpdateableView"/>.
		/// </remarks>
		/// <param name="deltaTime">Time since last update.</param>
		protected virtual void OnUpdate(TimeSpan deltaTime) { }

		/// <summary>
		/// Substitute for a proper destructor (or Unity OnDestroy).
		/// </summary>
		protected abstract void OnDispose();

		/// <inheritdoc cref="IGameObjectViewProvider.RequestView{TViewInterface}(PrefabViewReference{TViewInterface},Action{TViewInterface},Transform,bool)"/>
		/// <remarks>
		/// Requested views get disposed automatically, when this view gets disposed.
		/// </remarks>
		protected ViewHandle RequestView<TViewInterface>(
			PrefabViewReference<TViewInterface> viewReference,
			Action<TViewInterface> onViewLoadedCallback,
			Transform parent,
			bool instantiateInWorldSpace = false) where TViewInterface : class, IView
		{
			// TODO: Avoid garbage from closure.
			ViewHandle viewHandle = ViewProvider.RequestView(
				viewReference,
				view => OnViewLoaded(view, onViewLoadedCallback),
				parent,
				instantiateInWorldSpace);
			viewHandles.Add(viewHandle);

			return viewHandle;
		}

		/// <inheritdoc cref="IGameObjectViewProvider.RequestView{TViewInterface}(PrefabViewReference{TViewInterface},Action{TViewInterface},Transform,bool)"/>
		/// <remarks>
		/// Requested views get disposed automatically, when this view gets disposed.
		/// </remarks>
		protected ViewHandle RequestView<TViewInterface>(
			PrefabViewReference<TViewInterface> viewReference,
			Action<TViewInterface> onViewLoadedCallback,
			Transform parent,
			Vector3 position,
			Quaternion rotation) where TViewInterface : class, IView
		{
			// TODO: Avoid garbage from closure.
			ViewHandle viewHandle = ViewProvider.RequestView(
				viewReference,
				view => OnViewLoaded(view, onViewLoadedCallback),
				position,
				rotation,
				parent);
			viewHandles.Add(viewHandle);

			return viewHandle;
		}

		private void OnViewLoaded<TViewInterface>(
			TViewInterface view,
			Action<TViewInterface> onViewLoadedCallback)
			where TViewInterface : class, IView
		{
			// TODO: check if view should be added to children collection
			// ReSharper disable once HeapView.PossibleBoxingAllocation - Reason: Views are MonoBehaviours.
			// ReSharper disable once SuspiciousTypeConversion.Global - Reason: Implementations are expected to be in other assemblies.
			if (view is IUpdateableView updateableView)
			{
				updateableChildren.Add(updateableView);
			}

#if DEBUG
			if (view is ViewNode viewNode)
			{
				bool isChild = viewNode.transform.IsChildOf(transform);
				if (!isChild)
				{
					Logger.Warning?.Log($"Loaded view {viewNode.name} was not attached to a child of {name}.");
				}
			}
#endif

			onViewLoadedCallback?.Invoke(view);
		}

#region Validation
#if UNITY_EDITOR

		/// <summary>
		/// Makes sure this <see cref="ViewNode"/> is set as child at its correct parent <see cref="ViewNode"/> and recreates its own <see cref="children"/> if necessary.
		/// </summary>
		private void OnValidate()
		{
			ValidateViewNode(this);

			if (RecreateChildren(this))
			{
				Debug.Log($"Recreated {nameof(ViewNode)} children of {name}.", this);
			}
		}

		/// <summary>
		/// Checks if the given <see cref="IViewNode"/> is referenced as child at the correct parent <see cref="ViewNode"/>.<br/>
		/// The given <see cref="IViewNode"/> is added to <see cref="children"/> of the correct parent <see cref="ViewNode"/> and from <see cref="children"/> of any other <see cref="ViewNode"/>.
		/// </summary>
		public static void ValidateViewNode(IViewNode viewNode)
		{
			if (viewNode == null)
			{
				throw new ArgumentNullException(nameof(viewNode));
			}

			if (!(viewNode is Component viewNodeComponent))
			{
				throw new ArgumentException(
					$"Given {nameof(ViewNode)} is not a {nameof(Component)}.",
					nameof(viewNode));
			}

			if (TryFindParentViewNode(viewNode, out ViewNode actualParentViewNode))
			{
				if (!actualParentViewNode.children.Contains(viewNodeComponent))
				{
					bool recreatedParentChildren = RecreateChildren(actualParentViewNode);
					Debug.Assert(recreatedParentChildren);
					Debug.Log(
						$"Added {nameof(ViewNode)} {((MonoBehaviour) viewNode).name} as child to {actualParentViewNode.name}.",
						actualParentViewNode);
				}
			}
			else
			{
				// Some cases in which we expect a ViewNode to have a parent ViewNode.
				if (viewNodeComponent.transform.parent != null
				    || !(viewNode is ViewNode)
				    || viewNodeComponent.gameObject.GetComponents<ViewNode>().Length > 1)
				{
					Debug.LogWarning(
						$"Cannot not find parent {nameof(ViewNode)} for {viewNodeComponent.GetType().Name} on {viewNodeComponent.name}.");
				}
			}

			ViewNode[] viewNodesInScene = FindObjectsOfType<ViewNode>();
			IEnumerable<ViewNode> formerParentViewNodes =
				viewNodesInScene.Where(node => node.children.Contains(viewNodeComponent));
			foreach (ViewNode formerParentViewNode in formerParentViewNodes)
			{
				if (formerParentViewNode != actualParentViewNode)
				{
					formerParentViewNode.children.Remove(viewNodeComponent);

					Debug.Log(
						$"Removed {nameof(ViewNode)} {((MonoBehaviour) viewNode).name} as child from {formerParentViewNode.name}.",
						formerParentViewNode);
				}
			}
		}

		private static bool TryFindParentViewNode(IViewNode viewNode, out ViewNode parentViewNode)
		{
			if (viewNode is MonoBehaviour viewNodeMonoBehaviour)
			{
				return TryFindParentViewNode(viewNodeMonoBehaviour.transform, out parentViewNode);
			}

			parentViewNode = null;
			return false;
		}

		private static bool TryFindParentViewNode(Transform childTransform, out ViewNode parentViewNode)
		{
			Transform parentTransform = childTransform.parent;
			if (parentTransform == null)
			{
				parentViewNode = null;
				return false;
			}

			if (!parentTransform.TryGetComponent(out parentViewNode))
			{
				return TryFindParentViewNode(parentTransform, out parentViewNode);
			}

			return true;
		}

		/// <summary>
		/// Checks if the <see cref="children"/> of the given <see cref="ViewNode"/> are up to date.<br/>
		/// If the entries do not match the current <see cref="ViewNode"/> hierarchy, the <see cref="children"/> are recreated.
		/// </summary>
		private static bool RecreateChildren(ViewNode viewNode)
		{
			IViewNode[] subViewNodes = viewNode.transform.GetComponentsInChildren<IViewNode>(true);
			List<Component> viewNodeChildren = subViewNodes.Where(
				                                               node =>
					                                               TryFindParentViewNode(node, out ViewNode nodeParent)
					                                               && nodeParent == viewNode)
			                                               .Cast<Component>()
			                                               .ToList();
			if (viewNodeChildren.SequenceEqual(viewNode.children))
			{
				return false;
			}

			viewNode.children = viewNodeChildren;
			return true;
		}

		/// <inheritdoc />
		public void OnBeforeSerialize()
		{
			// fix broken child references
			for (int childIndex = children.Count; childIndex-- > 0; /*empty*/)
			{
				if (children[childIndex] == null)
				{
					children.RemoveAt(childIndex);
					Debug.Log($"Removed broken {nameof(ViewNode)} child reference from {name}.", this);
				}
			}
		}

		/// <inheritdoc />
		public void OnAfterDeserialize() { }
#endif
#endregion
	}
}
