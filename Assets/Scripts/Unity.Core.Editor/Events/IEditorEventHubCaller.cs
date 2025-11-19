using UnityEngine.SceneManagement;

namespace Unity.Core.Editor.Events
{
	/// <summary>
	/// Provides get access to call the events of the <see cref="IEditorEventHub"/>.
	/// </summary>
	public interface IEditorEventHubCaller
	{
		/// <summary>
		/// Calls the <see cref="IEditorEventHub.OnAssetsEdited"/> event.
		/// </summary>
		void CallOnAssetsEdited(string[] editedAssets);

		/// <summary>
		/// Calls the <see cref="IEditorEventHub.OnSceneOpened"/> event.
		/// </summary>
		void CallOnSceneOpened(Scene scene);

		/// <summary>
		/// Calls the <see cref="IEditorEventHub.OnActiveSceneChanged"/> event.
		/// </summary>
		void CallOnActiveSceneChanged(Scene activeScene);

		/// <summary>
		/// Calls the <see cref="IEditorEventHub.OnBeforeEnterPlayMode"/> event.
		/// </summary>
		void CallOnBeforeEnterPlayMode();

		/// <summary>
		/// Calls the <see cref="IEditorEventHub.Update"/> event.
		/// </summary>
		void CallUpdate();

		/// <summary>
		/// Calls the <see cref="IEditorEventHub.OnBeforeBuild"/> event.
		/// </summary>
		void CallOnBeforeBuild();
	}
}
