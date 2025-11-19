using UnityEditor;
using UnityEngine;
using Unity.Core.SmartList;

namespace Unity.Core.Editor.SmartList
{
	/// <summary>
	/// Inspector of the <see cref="BaseSmartList"/>.
	/// </summary>
	[CustomEditor(typeof(BaseSmartList))]
	[CanEditMultipleObjects]
	public abstract class BaseSmartListEditor : UnityEditor.Editor
	{
		private SerializedProperty viewportProperty;
		private SerializedProperty itemPrefabProperty;
		private SerializedProperty itemSizeProperty;
		private SerializedProperty itemSpacingProperty;

		private bool debugFoldout;

		private void OnEnable()
		{
			viewportProperty = serializedObject.FindProperty("viewport");
			itemPrefabProperty = serializedObject.FindProperty("itemPrefab");
			itemSizeProperty = serializedObject.FindProperty("itemSize");
			itemSpacingProperty = serializedObject.FindProperty("itemSpacing");
			viewportProperty = serializedObject.FindProperty("viewport");

			LoadSerializedProperties();
		}

		/// <summary>
		/// All additional <see cref="SerializedProperty"/>s of the implementation can be loaded here.
		/// </summary>
		protected abstract void LoadSerializedProperties();

		public override void OnInspectorGUI()
		{
			serializedObject.Update();
			DrawInspector();
			serializedObject.ApplyModifiedProperties();
		}

		private void DrawInspector()
		{
			EditorGUI.BeginDisabledGroup(Application.isPlaying);
			DrawListSettings();

			EditorGUI.EndDisabledGroup();

			EditorGUILayout.Space(10);
			DrawInspectorGui();

			EditorGUILayout.Space(10);
			if (Application.isPlaying)
			{
				DrawDebugInformation();
			}
		}

		private void DrawListSettings()
		{
			EditorGUILayout.LabelField("List Settings", EditorStyles.boldLabel);

			EditorGUILayout.PropertyField(viewportProperty);
			EditorGUILayout.PropertyField(itemPrefabProperty);

			EditorGUILayout.PropertyField(itemSizeProperty);
			if (itemSizeProperty.floatValue < 0)
			{
				itemSizeProperty.floatValue = 1;
			}

			EditorGUILayout.PropertyField(itemSpacingProperty);
			if (itemSpacingProperty.floatValue < 0)
			{
				itemSpacingProperty.floatValue = 1;
			}
		}

		/// <summary>
		/// The GUI of the implementation of the <see cref="BaseSmartList"/> can be drawn here.
		/// </summary>
		protected abstract void DrawInspectorGui();

		private void DrawDebugInformation()
		{
			debugFoldout = EditorGUILayout.Foldout(debugFoldout, "Debug Information");

			if (!debugFoldout)
			{
				return;
			}
			EditorGUI.BeginDisabledGroup(true);

			SerializedProperty displayableItemCountProperty = serializedObject.FindProperty("displayableItemCount");
			EditorGUILayout.PropertyField(displayableItemCountProperty);

			SerializedProperty totalSpacingProperty = serializedObject.FindProperty("totalSpacing");
			EditorGUILayout.PropertyField(totalSpacingProperty);

			SerializedProperty displayedSpacingProperty = serializedObject.FindProperty("displayedSpacing");
			EditorGUILayout.PropertyField(displayedSpacingProperty);

			SerializedProperty maxItemCountProperty = serializedObject.FindProperty("maxItemCount");
			EditorGUILayout.PropertyField(maxItemCountProperty);

			SerializedProperty maxStartIndexProperty = serializedObject.FindProperty("maxStartIndex");
			EditorGUILayout.PropertyField(maxStartIndexProperty);

			SerializedProperty startIndexProperty = serializedObject.FindProperty("startIndex");
			EditorGUILayout.PropertyField(startIndexProperty);

			SerializedProperty currentScrollValueProperty = serializedObject.FindProperty("currentScrollValue");
			EditorGUILayout.PropertyField(currentScrollValueProperty);

			SerializedProperty lastViewportLengthProperty = serializedObject.FindProperty("lastViewportLength");
			EditorGUILayout.PropertyField(lastViewportLengthProperty);

			EditorGUI.EndDisabledGroup();
		}
	}
}
