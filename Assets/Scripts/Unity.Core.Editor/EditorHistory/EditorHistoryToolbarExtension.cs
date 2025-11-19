using UnityEditor;
using UnityEngine;
using UnityToolbarExtender;

namespace Unity.Core.Editor.EditorHistory
{
    /// <summary>
    /// Enables user input to control editor history through shortcuts and menu items.
    /// </summary>
    [InitializeOnLoad]
    public class EditorHistoryToolbarExtension
    {
        static EditorHistoryToolbarExtension()
        {
            ToolbarExtender.LeftToolbarGUI.Add(OnLeftToolbarGUI);
        }

        private static void OnLeftToolbarGUI()
        {
            if(GUILayout.Button(new GUIContent(" < ", "Editor History - back")))
            {
                TryStepBack();
            }

            if(GUILayout.Button(new GUIContent(" > ", "Editor History - forward")))
            {
                TryStepForward();
            }
        }

        [MenuItem("Game/Editor History/Step Back %q")]
        private static void TryStepBack()
        {
            EditorHistory.HistoryTryStep(-1);
        }

        [MenuItem("Game/Editor History/Step Forward %e")]
        private static void TryStepForward()
        {
            EditorHistory.HistoryTryStep(+1);
        }
    }
}