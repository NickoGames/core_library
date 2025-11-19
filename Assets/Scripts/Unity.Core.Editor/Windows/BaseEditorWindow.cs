using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Unity.Core.Editor.Windows
{
	/// <summary>
	/// Base for all custom editor windows that would implement <see cref="EditorWindow"/>.<br/>
	/// Takes care of opening and closing the window instance and provides methods for its implementations to react on it.
	/// </summary>
	/// <typeparam name="TWindow">The type of the editor window.</typeparam>
	/// <remarks>
	/// This class will automatically register itself in the <see cref="EditorRegistry"/>.
	/// </remarks>
	public abstract class BaseEditorWindow<TWindow> : EditorWindow
		where TWindow : BaseEditorWindow<TWindow>
	{
		/// <summary>
		/// Path of the <see cref="VisualTreeAsset"/> that will be created and added to the <see cref="EditorWindow.rootVisualElement"/>.
		/// </summary>
		protected abstract string VisualTreeAssetPath { get; }

		/// <summary>
		/// The title of the window to display in the tab.
		/// </summary>
		protected abstract string WindowTitle { get; }

		private static TWindow instance;

		/// <summary>
		/// Will open a new instance of the <see cref="TWindow"/> or highlight the currently open instance.
		/// </summary>
		/// <param name="forceReopen">Forces the window to reopen when there is already an open instance.</param>
		/// <remarks>
		/// The window will open in the next frame and call the <see cref="CreateGUI"/> method which then creates the editor window.<br/>
		/// </remarks>
		public static void Open(bool forceReopen = false)
		{
			if (instance == null || forceReopen)
			{
				CheckAndCloseOpenInstance();
				GetWindow<TWindow>();
			}
			else
			{
				instance.Focus();
				instance.OnRefocused();
			}
		}

		private static void CheckAndCloseOpenInstance()
		{
			try
			{
				instance.Close();
			}
			catch
			{
				// ignored
			}
		}

		private void CreateGUI()
		{
			instance = (TWindow) this;
			instance.titleContent = new GUIContent(WindowTitle);

			CloneTreeAsset();
			EditorRegistry.RegisterEditor(this);
		}

		private void CloneTreeAsset()
		{
			var visualTree =
				AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(VisualTreeAssetPath);
			visualTree.CloneTree(rootVisualElement);
		}

		private void OnDestroy()
		{
			instance = null;
			OnDispose();
		}

		/// <summary>
		/// Will be called when the <see cref="Open"/> method as been called but there was already an open instance which was only focused again.
		/// </summary>
		protected virtual void OnRefocused() { }

		/// <summary>
		/// This method can be used to dispose all the content of the window.
		/// </summary>
		protected abstract void OnDispose();
	}
}
