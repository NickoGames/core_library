using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Unity.Core.PropertyDrawer
{
	/// <summary>
	/// <see cref="PropertyDrawer"/> for the <see cref="FolderPath"/><br/>
	/// The folder can be selected using <see cref="EditorUtility.OpenFolderPanel"/>.
	/// </summary>
	[CustomPropertyDrawer(typeof(FolderPath))]
	public class FolderPathDrawer : UnityEditor.PropertyDrawer
	{
		private const float selectButtonWidthPercentage = 0.4f;
		private const float minButtonWidth = 60;
		private const float maxButtonWidth = 60;

		public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
		{
			EditorGUI.BeginProperty(position, label, property);

			// name of the field
			position = EditorGUI.PrefixLabel(position, GUIUtility.GetControlID(FocusType.Passive), label);

			// indent for value
			int indent = EditorGUI.indentLevel;
			EditorGUI.indentLevel = 0;

			// Calculate rects
			float buttonWith = Mathf.Clamp(
				position.width * selectButtonWidthPercentage,
				minButtonWidth,
				maxButtonWidth);
			float valueWidth = position.width - buttonWith;

			var valueRect = new Rect(position.x, position.y, valueWidth, position.height);
			var buttonRect = new Rect(
				position.x + valueRect.width,
				position.y,
				buttonWith,
				position.height);

			// that's the actual value of the field
			SerializedProperty pathProperty = property.FindPropertyRelative("stringPath");
			string pathValue = pathProperty.stringValue;

			DrawValueField(valueRect, string.IsNullOrEmpty(pathValue) ? "None" : pathValue);

			// select button
			if (GUI.Button(buttonRect, "Select"))
			{
				string currentFolder = Path.Combine(Application.dataPath, pathValue);
				currentFolder = currentFolder.Replace(@"\", "/");

				string newPath = EditorUtility.OpenFolderPanel("Select folder", currentFolder, null);

				if (!ValidatePath(newPath, out string validatedPath))
				{
					EditorUtility.DisplayDialog(
						"Invalid path",
						"The selected path is invalid. \nCheck the selected path type.",
						"Ok");
				}
				else
				{
					pathProperty.stringValue = validatedPath;
					property.serializedObject.ApplyModifiedProperties();
				}

				GUIUtility.ExitGUI();
			}

			// set indent to default
			EditorGUI.indentLevel = indent;
			EditorGUI.EndProperty();
		}

		private void DrawValueField(Rect position, string value)
		{
			using (new EditorGUI.DisabledScope(true))
			{
				EditorGUI.TextField(position, value);
			}
		}

		private bool ValidatePath(string path, out string validatedPath)
		{
			if (!Directory.Exists(path))
			{
				validatedPath = string.Empty;
				return false;
			}

			var valueUri = new Uri(path);
			var assetsUri = new Uri(Application.dataPath);

			validatedPath = assetsUri.MakeRelativeUri(valueUri).ToString();
			return true;
		}
	}
}
