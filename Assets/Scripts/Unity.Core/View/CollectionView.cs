using System;
using Core.Dependency;
using Core.Disposing;
using Core.Events;
using UnityEngine;

namespace Unity.Core.View
{
	/// <summary>
	/// Base class for spawning and managing multiple sub views as part of a collection.
	/// </summary>
	/// <typeparam name="TView">View to spawn</typeparam>
	/// <typeparam name="TViewReference">PrefabViewReference of TView</typeparam>
	public abstract class CollectionView<TView, TViewReference> : GameObjectView
		where TView : class, IView, IDisposable
		where TViewReference : PrefabViewReference<TView>
	{
		public IEvent<int> OnViewCreated => onViewCreated;
		private readonly MultiRegisterEvent<int> onViewCreated = new();
		
		[SerializeField]
		private Transform spawnParent;
		
		[SerializeField]
		private TViewReference viewPrefab;
		
		private readonly DisposableList<TView> views = new();
		private readonly DisposableList<ViewHandle> viewHandles = new();

		private ViewHandle loadingHandle;
		private uint viewsToCreate;

		[Construct]
		private void Construct()
		{
			for (int i = spawnParent.childCount - 1; i >= 0; i--)
			{
				Destroy(spawnParent.GetChild(i).gameObject);
			}
		}
		
		/// <inheritdoc />
		protected override void OnDispose()
		{
			ClearAllViews();
		}

		public bool TryGetViewAtIndex(int index, out TView view)
		{
			if (index >= views.Count)
			{
				view = default;
				return false;
			}

			view = views[index];
			return true;
		}
		
		public void RequestViews(uint amount)
		{
			if (viewPrefab == null)
			{
				Logger.Error.Log($"{nameof(CollectionView<TView, TViewReference>)}: No prefab set.");
				return;
			}
			
			ClearAllViews();
            
			viewsToCreate = amount;

			for (int i = 0; i < amount && i < views.Count; i++)
			{
				onViewCreated.Invoke(i);
				viewsToCreate -= 1;
			}
            
			CreateRequestedViews();
		}
		
		// TODO: rework this to load in parallel, not one after another
		// probably requires loading handle to be stored to be given in to the ViewLoaded method
		private void CreateRequestedViews()
		{
			if (viewsToCreate <= 0)
			{
				return;
			}
            
			loadingHandle.Dispose();
			loadingHandle = RequestView(viewPrefab, NewViewLoaded, spawnParent);

			void NewViewLoaded(TView loadedView)
			{
				viewHandles.Add(loadingHandle);
				loadingHandle = ViewHandle.Invalid;

				views.Add(loadedView);
				onViewCreated.Invoke(views.Count - 1);

				viewsToCreate -= 1;
				CreateRequestedViews();
			}
		}

		private void ClearAllViews()
		{
			loadingHandle.Dispose();
			viewHandles.Dispose();
			viewHandles.Clear();
			views.Clear();
		}
		
#if UNITY_EDITOR
		public void ClearDebugElements()
		{
			for (int i = spawnParent.childCount - 1; i >= 0; i--)
			{
				DestroyImmediate(spawnParent.GetChild(i).gameObject);
			}
		}
		
		public void SpawnDebugElements(int amount)
		{
			ClearDebugElements();
			
			if (!viewPrefab.RuntimeKeyIsValid())
			{
				Debug.LogWarning($"{nameof(CollectionView<TView, TViewReference>)}: {nameof(viewPrefab)} is null.");
				return;
			}
			
			for (int i = 0; i < amount; i++)
			{
				Instantiate(viewPrefab.editorAsset, spawnParent);
			}
		}
#endif
	}
}
