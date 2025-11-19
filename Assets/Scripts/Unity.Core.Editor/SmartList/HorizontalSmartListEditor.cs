using Unity.Core.SmartList;
using UnityEditor;

namespace Unity.Core.Editor.SmartList
{
	/// <summary>
	/// Inspector of the <see cref="HorizontalSmartList"/>.
	/// </summary>
	[CustomEditor(typeof(HorizontalSmartList))]
	[CanEditMultipleObjects]
	public class HorizontalBaseSmartListEditor : BaseSmartListEditor
	{
		private SerializedProperty controlItemWidthProperty;
		private SerializedProperty dragSensitivityProperty;
		private SerializedProperty scrollSensitivityProperty;

		/// <inheritdoc />
		protected override void LoadSerializedProperties()
		{
			controlItemWidthProperty = serializedObject.FindProperty("controlItemWidth");
			dragSensitivityProperty = serializedObject.FindProperty("dragSensitivity");
			scrollSensitivityProperty = serializedObject.FindProperty("scrollSensitivity");
		}

		/// <inheritdoc />
		protected override void DrawInspectorGui()
		{
			EditorGUILayout.LabelField("Horizontal List Settings", EditorStyles.boldLabel);

			EditorGUILayout.PropertyField(controlItemWidthProperty);

			EditorGUILayout.PropertyField(dragSensitivityProperty);
			EditorGUILayout.PropertyField(scrollSensitivityProperty);
		}
	}
}
