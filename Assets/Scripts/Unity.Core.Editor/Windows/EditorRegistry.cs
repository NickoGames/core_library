using System;
using System.Collections.Generic;
using Unity.Core.Editor.BuildManager.Attributes;
using Unity.Core.Editor.Events;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Unity.Core.Editor
{
	/// <summary>
	/// This is where all custom editors need to register themselves when being opened using <see cref="RegisterEditor{TEditor}"/>.<br/>
	/// The registry will then automatically assign them to their corresponding <see cref="IEditorContext"/>.<br/>
	/// The game-specific implementation of this class has to to create the <see cref="IEditorContext"/>s for all editors and add them using <see cref="AddEditorContext{TEditor,TContext}"/>.
	/// </summary>
	/// <remarks>
	/// This class does inherit from the <see cref="AssetPostprocessor"/>, therefore the <a href="https://docs.unity3d.com/ScriptReference/AssetPostprocessor.OnPostprocessAllAssets.html">OnPostprocessAllAssets</a> method should be used to create the <see cref="IEditorContext"/>s.<br/>
	/// The game specific instance then needs to call <see cref="SetInstance{TRegistry}"/> inside of the OnPostprocessAllAssets in order to be created.<br/>
	/// <br/>
	/// This class does also take care of calling the events on the <see cref="IEditorContext.EventHubCaller"/> methods of all added <see cref="IEditorContext"/>s.
	/// </remarks>
	/// <code>
	/// // this is example on how the game-specific instance should implement the OnPostprocessAllAssets method.
	/// private static void OnPostprocessAllAssets(
	/// string[] importedAssets,
	///		string[] deletedAssets,
	///		string[] movedAssets,
	///		string[] movedFromAssetPaths,
	///		bool didDomainReload)
	/// {
	///		if (didDomainReload)
	///		{
	///			SetInstance&lt;GameSpecificImplementation&gt;();
	///		}
	///		else
	///		{
	///			// this is required in order to be able to invoke the <see cref="IEditorEventHub.OnAssetsEdited"/> of the <see cref="IEditorContext"/>s.
	///			OnAssetsChanged(importedAssets, deletedAssets, movedAssets, movedFromAssetPaths);
	///		}
	/// }
	/// </code>
	public abstract class EditorRegistry : AssetPostprocessor
	{
#region Singleton Pattern
		private static EditorRegistry instance;

		/// <summary>
		/// Sets the game-specific implementation of the <see cref="EditorRegistry"/>.
		/// </summary>
		/// <remarks>
		/// This should be called at the very beginning of the <a href="https://docs.unity3d.com/ScriptReference/AssetPostprocessor.OnPostprocessAllAssets.html">OnPostprocessAllAssets</a> method.<br/>
		/// </remarks>
		protected static void SetInstance<TRegistry>()
			where TRegistry : EditorRegistry, new()
		{
			instance = new TRegistry();
		}
#endregion

		private Dictionary<Type, IEditorContext> contextsByEditorType = new();

		protected EditorRegistry()
		{
			CreateEditorContexts();

			EditorSceneManager.sceneOpened += SceneOpened;
			EditorSceneManager.activeSceneChangedInEditMode += ActiveSceneChanged;
			EditorApplication.playModeStateChanged += PlayModeStateChanged;
			EditorApplication.update += EditorUpdate;
			AssemblyReloadEvents.beforeAssemblyReload += Dispose;
		}

		private void Dispose()
		{
			EditorSceneManager.sceneOpened -= SceneOpened;
			EditorSceneManager.activeSceneChangedInEditMode -= ActiveSceneChanged;
			EditorApplication.playModeStateChanged -= PlayModeStateChanged;
			EditorApplication.update -= EditorUpdate;
			AssemblyReloadEvents.beforeAssemblyReload -= Dispose;

			OnDispose();
		}

		/// <summary>
		/// Registers the <see cref="TEditor"/> instance and adds it to the corresponding <see cref="IEditorContext"/>.
		/// </summary>
		public static void RegisterEditor<TEditor>(TEditor editor) where TEditor : class
		{
			Type editorType = editor.GetType();
			if (instance.contextsByEditorType.TryGetValue(editorType, out var context))
			{
				context.AddEditor(editor);
			}
			else
			{
				Debug.LogError($"There is no  {nameof(IEditorContext)} for editors of type {editorType.Name}.");
			}
		}

		/// <summary>
		/// Adds the specific <see cref="TContext"/> instance for the <see cref="TEditor"/> type.
		/// </summary>
		protected void AddEditorContext<TEditor, TContext>(TContext context)
			where TContext : IEditorContext
		{
			Type editorType = typeof(TEditor);
			if (contextsByEditorType.TryGetValue(editorType, out IEditorContext existingContext))
			{
				Debug.LogError($"There is already an {nameof(IEditorContext)} added for editors of type {editorType.Name}: {existingContext.GetType().Name}");
				return;
			}

			contextsByEditorType.Add(typeof(TEditor), context);
		}

		/// <inheritdoc cref="IDisposable.Dispose"/>>
		protected abstract void OnDispose();

		/// <summary>
		/// The <see cref="IEditorContext"/> instances for all existing editors should be created here and added using the <see cref="AddEditorContext{TEditor,TContext}"/> method.
		/// </summary>
		protected abstract void CreateEditorContexts();

#region Events
		protected static void OnAssetsChanged(
			string[] importedAssets,
			string[] deletedAssets,
			string[] movedFromAssetPaths)
		{
			var allAssetsList = new List<string>();
			allAssetsList.AddRange(importedAssets);
			allAssetsList.AddRange(deletedAssets);
			allAssetsList.AddRange(movedFromAssetPaths);

			string[] allAssetsArray = allAssetsList.ToArray();

			foreach (IEditorContext editorContext in instance.contextsByEditorType.Values)
			{
				editorContext.EventHubCaller.CallOnAssetsEdited(allAssetsArray);
			}
		}

		private void SceneOpened(Scene scene, OpenSceneMode mode)
		{
			foreach (IEditorContext editorContext in instance.contextsByEditorType.Values)
			{
				editorContext.EventHubCaller.CallOnSceneOpened(scene);
			}
		}

		private void ActiveSceneChanged(Scene previous, Scene current)
		{
			foreach (IEditorContext editorContext in instance.contextsByEditorType.Values)
			{
				editorContext.EventHubCaller.CallOnActiveSceneChanged(current);
			}
		}

		[RunBeforeBuild]
		private static void BeforeBuild()
		{
			foreach (IEditorContext editorContext in instance.contextsByEditorType.Values)
			{
				editorContext.EventHubCaller.CallOnBeforeBuild();
			}
		}

		private void PlayModeStateChanged(PlayModeStateChange playModeState)
		{
			foreach (IEditorContext editorContext in instance.contextsByEditorType.Values)
			{
				editorContext.EventHubCaller.CallOnBeforeEnterPlayMode();
			}
		}

		private void EditorUpdate()
		{
			foreach (IEditorContext editorContext in instance.contextsByEditorType.Values)
			{
				editorContext.EventHubCaller.CallUpdate();
			}
		}

		#endregion
	}
}
