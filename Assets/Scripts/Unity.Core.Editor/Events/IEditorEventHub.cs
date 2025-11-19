using Core.Events;
using UnityEngine.SceneManagement;

namespace Unity.Core.Editor.Events
{
	/// <summary>
	/// Provides events related to the flow of the <see cref="UnityEditor"/>.
	/// </summary>
	public interface IEditorEventHub
	{
		/// <summary>
		/// Will be called if assets have been edited outside of unity.
		/// </summary>
		IEvent OnAssetsEdited { get; }

		/// <summary>
		/// Will be called when a new <see cref="Scene"/> as opened.
		/// </summary>
		IEvent<Scene> OnSceneOpened { get; }

		/// <summary>
		/// Will be called when the active <see cref="Scene"/> changed.
		/// </summary>
		IEvent<Scene> OnActiveSceneChanged { get; }

		/// <summary>
		/// Will be called right before entering the playmode. 
		/// </summary>
		IEvent OnBeforeEnterPlayMode { get; }

		/// <summary>
		/// Frequent update event in the unity editor.
		/// </summary>
		IEvent Update { get; }

		/// <summary>
		/// Will be called right before the application is build.
		/// </summary>
		IEvent OnBeforeBuild { get; }
	}
}
