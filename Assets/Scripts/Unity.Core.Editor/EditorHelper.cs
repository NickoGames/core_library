using UnityEditor;
using UnityEngine;

namespace Unity.Core.Editor
{
	public class EditorHelper
	{
		public static Texture2D GetPrefabPreview(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				return null;
			}

			GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
			var editor = UnityEditor.Editor.CreateEditor(prefab);
			Texture2D tex = editor.RenderStaticPreview(path, null, 200, 200);
			EditorWindow.DestroyImmediate(editor);
			return tex;
		}
	}
}
