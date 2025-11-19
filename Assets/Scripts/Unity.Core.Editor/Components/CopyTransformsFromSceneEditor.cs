using UnityEditor;
using UnityEngine;

namespace Unity.Core.Editor.Components
{
	[CustomEditor(typeof(CopyTransformsFromScene))]
	public class CopyTransformsFromSceneEditor : UnityEditor.Editor
	{
		private CopyTransformsFromScene Target => (CopyTransformsFromScene)target;

		public override void OnInspectorGUI()
		{
			base.OnInspectorGUI();
			if (Target.CanCopy && GUILayout.Button("Copy"))
			{
				Target.Copy();
			}
		}
	}
}
