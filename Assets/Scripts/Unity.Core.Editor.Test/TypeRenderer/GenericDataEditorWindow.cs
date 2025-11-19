using Core.Dependency;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Unity.Core.Editor.Test.TypeRenderer
{
	public class GenericDataEditorWindow : EditorWindow
	{
		private static EditorWindow _window;
		private static GenericDataEditor genericDataEditor;

		//[MenuItem("Tools/Editors/Generic Data Editor/Open #F2")]
		public static void OpenDataEditor()
		{
			_window = GetWindow<GenericDataEditorWindow>();
			_window.titleContent = new GUIContent(nameof(GenericDataEditor));
		}

		public void CreateGUI()
		{
			VisualElement root = rootVisualElement;

			var visualTree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
				"Assets/Scripts/Unity.Core.Editor.Test/TypeRenderer/GenericDataEditor.uxml");
			visualTree.CloneTree(root);

			var dependencyContainer = new DependencyContainer();
			genericDataEditor = new GenericDataEditor(dependencyContainer, new GenericDataEditorModel(), root);
		}

		public static void Dispose()
		{
			genericDataEditor.Dispose();
		}
	}
}
