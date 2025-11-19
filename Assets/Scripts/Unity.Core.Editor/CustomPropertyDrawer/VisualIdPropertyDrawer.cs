using Unity.Core.Visualization;
using UnityEditor;
using UnityEngine;

namespace Unity.Core.Editor.CustomPropertyDrawer
{
	/// <summary>
	/// Custom drawer for unity to not click so often :)
	/// </summary>
	[UnityEditor.CustomPropertyDrawer(typeof(VisualId))]
	public class VisualIdPropertyDrawer : UnityEditor.PropertyDrawer
	{
		public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
		{
			SerializedProperty idValueProperty = property.FindPropertyRelative("id");
			idValueProperty.intValue = EditorGUI.IntField(position, property.displayName, idValueProperty.intValue);
			property.serializedObject.ApplyModifiedProperties();
		}
	}
}
