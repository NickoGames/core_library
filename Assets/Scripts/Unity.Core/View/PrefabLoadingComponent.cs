using Core.Dependency;
using Core.Events;
using UnityEngine;

namespace Unity.Core.View
{
	/// <summary>
	/// Loads <see cref="PrefabViewReference{TViewInterface}"/> of type <see cref="TViewInterface"/>. <br/>
	/// Exposes <see cref="OnPrefabLoaded"/>.
	/// </summary>
	/// <typeparam name="TViewInterface">View type to load</typeparam>
	/// <typeparam name="TPrefabReference">Prefab Reference of <see cref="TViewInterface"/></typeparam>
	public abstract class PrefabLoadingComponent<TViewInterface, TPrefabReference> : ViewNode, IRunnableView
		where TViewInterface : class, IView
		where TPrefabReference : PrefabViewReference<TViewInterface>
	{
		public IEvent<TViewInterface> OnPrefabLoaded => onPrefabLoaded;
		private readonly MultiRegisterEvent<TViewInterface> onPrefabLoaded = new();

		[SerializeField]
		private TPrefabReference defaultPrefab;
        
		private ViewHandle currentPrefab;
		private ViewHandle loadingPrefab;

		/// <inheritdoc />
		protected override void OnRun()
		{
			if (defaultPrefab.RuntimeKeyIsValid())
			{
				Load(defaultPrefab);
			}
		}

		public void Load(TPrefabReference prefab)
		{
			loadingPrefab.Dispose();
			loadingPrefab = RequestView(prefab, OnLoaded, transform);
		}

		private void OnLoaded(TViewInterface loadedView)
		{
			currentPrefab.Dispose();
			currentPrefab = loadingPrefab;
			loadingPrefab = ViewHandle.Invalid;
            
			onPrefabLoaded.Invoke(loadedView);
		}
        
#if UNITY_EDITOR
		protected void OnValidate()
		{
			ViewNode.ValidateViewNode(this);
		}
#endif
	}
}