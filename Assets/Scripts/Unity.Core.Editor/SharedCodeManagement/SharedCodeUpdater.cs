using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditorInternal;
using UnityEngine;

namespace Unity.Core.Editor.SharedCodeManagement
{
	/// <summary>
	/// Depending on set editor preferences by <see cref="SharedCodeSettingsProvider"/> the SharedCodeUpdater
	/// will copy the dll's and pdb's of all defined shared code assemblies in the
	/// referenced <see cref="SharedCodeSettings"/>.
	/// </summary>
	public static class SharedCodeUpdater
	{
		[DidReloadScripts]
		private static void OnScriptsReloaded()
		{
			bool isAutomaticSharedCodeCopyEnabled =
				EditorPrefs.GetBool(SharedCodeSettingsProvider.AutomaticCopyEnabledKey);
			if (!isAutomaticSharedCodeCopyEnabled)
			{
				return;
			}

			int numFiledCopied = CopySharedCode();

			if (EditorPrefs.GetBool(SharedCodeSettingsProvider.EnableDebugLogKey))
			{
				string message = $"Copied {numFiledCopied} assemblies successfully.";
				Debug.Log($"Shared Code Updater: {message}.");
			}
		}

		public static int CopySharedCode()
		{
			string copyDestinationSharedCode = EditorPrefs.GetString(SharedCodeSettingsProvider.CopyDestinationKey);

			if (!Directory.Exists(copyDestinationSharedCode))
			{
				// ShowErrorDialog("No valid target folder set!");
				LogError("No valid target folder set!");
				return 0;
			}
			
			if (!SharedCodeSettings.HasDefaultInstance)
			{
				// ShowErrorDialog("Could not load settings file!");
				LogError("Could not load settings file!");
				return 0;
			}

			string projectPath = Path.GetDirectoryName(Application.dataPath);
			string scriptAssembliesPath = Path.Combine(projectPath, "Library", "ScriptAssemblies");
			string[] filesToCopy = new string[2];

			int copyCount = 0;
			foreach (AssemblyDefinitionAsset assemblyToCopy in SharedCodeSettings.DefaultInstance.AssembliesToCopy)
			{
				filesToCopy[0] = $"{assemblyToCopy.name}.dll";
				filesToCopy[1] = $"{assemblyToCopy.name}.pdb";

				foreach (string fileToCopy in filesToCopy)
				{
					string sourceFilePath = Path.Combine(scriptAssembliesPath, fileToCopy);
					string destinationFilePath = Path.Combine(copyDestinationSharedCode, fileToCopy);
					File.Copy(sourceFilePath, destinationFilePath, true);
				}

				++copyCount;
			}

			return copyCount;
		}

		private static void ShowErrorDialog(string errorMessage)
		{
			bool dialogResult = EditorUtility.DisplayDialog(
				"Shared Code Updater",
				errorMessage,
				"Settings",
				"cancel");

			if (dialogResult)
			{
				SettingsService.OpenUserPreferences("Preferences/Shared Code Management");
			}
		}

		private static void LogError(string errorMessage)
		{
			if (EditorPrefs.GetBool(SharedCodeSettingsProvider.EnableDebugLogKey))
			{
				Debug.Log($"Shared Code Updater: {errorMessage}");
			}
		}
	}
}
