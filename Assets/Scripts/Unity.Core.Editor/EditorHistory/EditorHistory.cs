using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;

namespace Unity.Core.Editor.EditorHistory
{
	/// <summary>
	/// Creates a history of selected objects in the editor.
	/// </summary>
	/// <remarks>
	/// Stepping through the history doesn't change it. So moving back and forth is possible. <br/>
	/// Stepping back changes the current point in history and selecting objects manually will clear all future history.
	/// </remarks>
	[InitializeOnLoad]
	public class EditorHistory
	{
		private const string KeyIsInitializationDone = "IsInitializationDone";
		public const string KeyHistoryItemIDArray = "HistoryItemIdArray";
		public const string KeyCurrentHistoryIndex = "CurrentHistoryIndex";
			
		public const int HistoryLength = 50;

		private static bool skipSelectionChange;

		static EditorHistory()
		{
			if (!SessionState.GetBool(KeyIsInitializationDone, false))
			{
				SessionState.SetBool(KeyIsInitializationDone, true);
				
				SessionState.SetIntArray(KeyHistoryItemIDArray, new int[HistoryLength]);
				SessionState.SetInt(KeyCurrentHistoryIndex, -1);
			}
			
			Selection.selectionChanged += OnSelectionChanged;
		}

		private static void OnSelectionChanged()
		{
			if (skipSelectionChange)
			{
				skipSelectionChange = false;
				return;
			}
			
			int itemToAdd = Selection.activeInstanceID;
			
			if (itemToAdd == 0)
			{
				return;
			}

			int[] historyItemIDArray = SessionState.GetIntArray(KeyHistoryItemIDArray, new int[HistoryLength]);
			int currentHistoryIndex = SessionState.GetInt(KeyCurrentHistoryIndex, 0);
			
			if (historyItemIDArray.Contains(itemToAdd))
			{
				List<int> historyItemIDList = historyItemIDArray.ToList();
				historyItemIDList.Remove(itemToAdd);
				historyItemIDList.Insert(currentHistoryIndex, itemToAdd);
				historyItemIDArray = historyItemIDList.ToArray();
			}
			else if (currentHistoryIndex >= HistoryLength - 1)
			{
				List<int> historyItemIDList = historyItemIDArray.ToList();
				historyItemIDList.RemoveAt(0);
				historyItemIDList.Add(itemToAdd);
				historyItemIDArray = historyItemIDList.ToArray();
				currentHistoryIndex = HistoryLength - 1;
			}
			else
			{
				historyItemIDArray[++currentHistoryIndex] = itemToAdd;
			}

			int[] cleanedHistoryItemIDArray = new int[HistoryLength];
			Array.Copy(historyItemIDArray, cleanedHistoryItemIDArray, currentHistoryIndex + 1);
			
			SessionState.SetIntArray(KeyHistoryItemIDArray, cleanedHistoryItemIDArray);
			SessionState.SetInt(KeyCurrentHistoryIndex, currentHistoryIndex);
		}

		public static void HistoryTryStep(int direction)
		{
			int[] historyItemIDArray = SessionState.GetIntArray(KeyHistoryItemIDArray, new int[HistoryLength]);
			int currentHistoryIndex = SessionState.GetInt(KeyCurrentHistoryIndex, 0);
			int newIndex = currentHistoryIndex + direction;

			if (newIndex < 0 
			    || newIndex >= HistoryLength 
			    || historyItemIDArray[newIndex] == 0)
			{
				return;
			}
			
			skipSelectionChange = true;
			
			Selection.activeInstanceID = historyItemIDArray[newIndex];
			SessionState.SetInt(KeyCurrentHistoryIndex, newIndex);
		}

		public static void ResetHistory()
		{
			SessionState.SetIntArray(KeyHistoryItemIDArray, new int[HistoryLength]);
			SessionState.SetInt(KeyCurrentHistoryIndex, -1);
		}
	}
}
