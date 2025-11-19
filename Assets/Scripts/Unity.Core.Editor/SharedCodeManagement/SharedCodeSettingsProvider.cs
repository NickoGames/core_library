using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Unity.Core.Editor.SharedCodeManagement
{
	/// <summary>
	/// Responsible for the "Shared Code Management" preferences menu. <br />
	/// Allows users to set their local settings on if shared code should be automatically copied, if so
	/// where to and which assemblies will be included. <br />
	/// Also exposes <see cref="AutomaticCopyEnabledKey"/>, <see cref="CopyDestinationKey"/> and
	/// </summary>
	public class SharedCodeSettingsProvider : SettingsProvider
	{
		public const string SettingsPath = "Preferences/Game/Shared Code Management";

		public const string AutomaticCopyEnabledKey = "SharedCode_AutomaticCopyEnabled";
		public const string EnableDebugLogKey = "SharedCode_DebugLoggingEnabled";
		public const string CopyDestinationKey = "SharedCode_CopyDestination";

		private bool isAutomaticSharedCodeCopyEnabled;
		private bool isDebugLoggingEnabled;
		private string copyDestinationSharedCode;
		private SharedCodeSettings sharedCodeSettings;

		[SettingsProvider]
		private static SettingsProvider CreateSharedCodeSettingsProvider()
		{
			return new SharedCodeSettingsProvider(SettingsPath, SettingsScope.User);
		}

		private SharedCodeSettingsProvider(string path, SettingsScope scopes, IEnumerable<string> keywords = null)
			: base(path, scopes, keywords)
		{
			isAutomaticSharedCodeCopyEnabled = EditorPrefs.GetBool(AutomaticCopyEnabledKey);
			isDebugLoggingEnabled = EditorPrefs.GetBool(EnableDebugLogKey);
			copyDestinationSharedCode = EditorPrefs.GetString(CopyDestinationKey);

			sharedCodeSettings = SharedCodeSettings.DefaultInstance;
		}

		[MenuItem("Game/Shared Code/Open settings ..")]
		private static void OpenSettings()
		{
			SettingsService.OpenUserPreferences(SharedCodeSettingsProvider.SettingsPath);
		}

		[MenuItem("Game/Shared Code/Copy shared assemblies")]
		private static void CopySharedCode()
		{
			int numFiledCopied = SharedCodeUpdater.CopySharedCode();

			string message = $"Copied {numFiledCopied} assemblies successfully.";
			EditorUtility.DisplayDialog("Shared Code Updater", message, "Ok");
		}

		public override void OnGUI(string searchContext)
		{
			// display and set
			EditorGUILayout.BeginHorizontal();
			isAutomaticSharedCodeCopyEnabled =
				EditorGUILayout.Toggle("Automatic Copy", isAutomaticSharedCodeCopyEnabled);
			EditorGUILayout.EndHorizontal();

			EditorGUILayout.BeginHorizontal();
			isDebugLoggingEnabled =
				EditorGUILayout.Toggle("Debug Logging", isDebugLoggingEnabled);
			EditorGUILayout.EndHorizontal();

			EditorGUILayout.BeginHorizontal();
			string newCopyDestinationSharedCode =
				EditorGUILayout.TextField("Copy Destination Folder", copyDestinationSharedCode);

			if (GUILayout.Button("Browse"))
			{
				newCopyDestinationSharedCode = EditorUtility.OpenFolderPanel("Copy Destination Folder", "", "");
			}

			EditorGUILayout.EndHorizontal();

			EditorGUILayout.BeginHorizontal();
			EditorGUI.BeginDisabledGroup(true);
			sharedCodeSettings = (SharedCodeSettings)EditorGUILayout.ObjectField(
				"Settings File",
				sharedCodeSettings,
				typeof(SharedCodeSettings),
				false);
			EditorGUI.EndDisabledGroup();
			EditorGUILayout.EndHorizontal();

			// validate and save
			EditorPrefs.SetBool(AutomaticCopyEnabledKey, isAutomaticSharedCodeCopyEnabled);
			EditorPrefs.SetBool(EnableDebugLogKey, isDebugLoggingEnabled);

			if (Directory.Exists(newCopyDestinationSharedCode))
			{
				EditorPrefs.SetString(CopyDestinationKey, newCopyDestinationSharedCode);
				copyDestinationSharedCode = newCopyDestinationSharedCode;
			}
		}
	}
}
