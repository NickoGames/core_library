using System.IO;
using Core.Events;
using Unity.Core.Editor.Events;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Unity.Core.Editor
{
	// TODO: The hub should take care of only invoking OnAssetsEdited if assets of the editor itself were changed compare path?
	/// <summary>
	/// Implementation of the <see cref="IEditorEventHub"/> and <see cref="IEditorEventHubCaller"/> to provide get and set access.
	/// </summary>
	public class EditorEventHub : IEditorEventHub, IEditorEventHubCaller
	{
		/// <inheritdoc />
		public IEvent OnAssetsEdited => onAssetsEdited;
		private MultiRegisterEvent onAssetsEdited = new();

		/// <inheritdoc />
		public IEvent<Scene> OnSceneOpened => onSceneOpened;
		private MultiRegisterEvent<Scene> onSceneOpened = new();

		/// <inheritdoc />
		public IEvent<Scene> OnActiveSceneChanged => onActiveSceneChanged;
		private MultiRegisterEvent<Scene> onActiveSceneChanged = new();

		/// <inheritdoc />
		public IEvent OnBeforeEnterPlayMode => onBeforeEnterPlayMode;
		private MultiRegisterEvent onBeforeEnterPlayMode = new();

		/// <inheritdoc />
		public IEvent Update => update;
		private MultiRegisterEvent update = new();

		/// <inheritdoc />
		public IEvent OnBeforeBuild => onBeforeBuild;
		private MultiRegisterEvent onBeforeBuild = new();

		private readonly string assetRootDirectory;

		public EditorEventHub() { }

		/// <param name="assetRootDirectory">The root directory for all assets that should be observed and can trigger the <see cref="OnAssetsEdited"/> event.</param>
		public EditorEventHub(DirectoryInfo assetRootDirectory)
		{
			this.assetRootDirectory = assetRootDirectory.FullName.Replace(@"\", "/").Replace(Application.dataPath, "");
		}

		/// <inheritdoc />
		public void CallOnAssetsEdited(string[] editedAssets)
		{
			if (assetRootDirectory is null)
			{
				onAssetsEdited.Invoke();
				return;
			}

			foreach (string editedAssetPath in editedAssets)
			{
				if (editedAssetPath.Contains(assetRootDirectory))
				{
					onAssetsEdited.Invoke();
					break;
				}
			}
		}

		/// <inheritdoc />
		public void CallOnSceneOpened(Scene scene)
		{
			onSceneOpened.Invoke(scene);
		}

		/// <inheritdoc />
		public void CallOnActiveSceneChanged(Scene activeScene)
		{
			onActiveSceneChanged.Invoke(activeScene);
		}

		/// <inheritdoc />
		public void CallOnBeforeEnterPlayMode()
		{
			onBeforeEnterPlayMode.Invoke();
		}

		/// <inheritdoc />
		public void CallUpdate()
		{
			update.Invoke();
		}

		/// <inheritdoc />
		public void CallOnBeforeBuild()
		{
			onBeforeBuild.Invoke();
		}
	}
}
