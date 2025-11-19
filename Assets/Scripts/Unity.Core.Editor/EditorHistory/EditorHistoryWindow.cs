using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Unity.Core.Editor.EditorHistory
{
	/// <summary>
	/// Provides editor window with information about the current editor selection history.
	/// </summary>
	public class EditorHistoryWindow : EditorWindow
	{
		private Vector2 scrollPosition;
		
		[MenuItem("Game/Editor History/Open Window ..")]
		private static void New()
		{
			EditorHistoryWindow window = GetWindow<EditorHistoryWindow>("Editor History");
			window.Show();
		}

		private void OnInspectorUpdate()
		{
			Repaint();
		}

		private void OnGUI()
		{
			int[] itemIdHistory = SessionState.GetIntArray(EditorHistory.KeyHistoryItemIDArray, new int[EditorHistory.HistoryLength]);
			int currentHistoryIndex = SessionState.GetInt(EditorHistory.KeyCurrentHistoryIndex, 0);

			int validItemIdCount = itemIdHistory.Count(i => i != 0);

			// controls
			EditorGUILayout.BeginHorizontal();
			
			if (GUILayout.Button("Reset", GUILayout.Width(100f)))
			{
				EditorHistory.ResetHistory();
			}
			
			EditorGUILayout.EndHorizontal();
			
			// info
			EditorGUILayout.BeginHorizontal();
			
			GUILayout.Label($"Elements in History: {validItemIdCount}", GUILayout.Width(150f));
			GUILayout.Label($"Current Index: {currentHistoryIndex}", GUILayout.Width(150f));
			
			EditorGUILayout.EndHorizontal();
			
			// list view
			scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition, GUILayout.MaxHeight(500f));
			
			for (var i = 0; i < itemIdHistory.Length; i++)
			{
				int itemId = itemIdHistory[i];
				Object itemObject = EditorUtility.InstanceIDToObject(itemId);

				if (itemId == 0)
				{
					continue;
				}

				EditorGUILayout.BeginHorizontal();
				
				GUILayout.Label($"{i}: ", GUILayout.Width(20f));
				
				bool pressed = GUILayout.Button($"{itemObject.name}", GUILayout.Width(300f));
				if (pressed)
				{
					Selection.activeInstanceID = itemId;
				}
				
				EditorGUILayout.EndHorizontal();
			}
			
			EditorGUILayout.EndScrollView();
		}
	}
}