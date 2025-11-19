using System.Collections.Generic;
using System.Linq;
using Core.Events;
using Core.Localization;
using Unity.Core.Localization;
using UnityEditor;
using UnityEngine;

namespace Unity.Core.Editor.Localization
{
	/// <summary>
	/// AN entry in the project settings that defines which <see cref="LocalizationSettings"/> is used in the editor.
	/// </summary>
	public class LocalizationSettingsProvider : SettingsProvider
	{
		/// <summary>
		/// Called when the settings are changed.
		/// </summary>
		public static IEvent<LocalizationSettings> OnChange => _onChange;
		private static readonly MultiRegisterEvent<LocalizationSettings> _onChange =
			new MultiRegisterEvent<LocalizationSettings>();
		
		private const string ProjectSettingsPath = "Game/Localization";

		[SettingsProvider]
		private static SettingsProvider New()
		{
			Debug.Log($"Creating {nameof(LocalizationSettingsProvider)} ..");

			return new LocalizationSettingsProvider(ProjectSettingsPath, SettingsScope.Project);
		}

		[MenuItem("Game/Localization/Open settings ..")]
		private static void OpenSettings()
		{
			SettingsService.OpenProjectSettings(ProjectSettingsPath);
		}

		public static void OpenSettingsWindow()
		{
			SettingsService.OpenProjectSettings(ProjectSettingsPath);
		}

		private readonly LocalizationSettings localizationSettings;
		private int defaultLanguageSelectionIndex;

		public LocalizationSettingsProvider(string path, SettingsScope scopes, IEnumerable<string> keywords = null) :
			base(path, scopes, keywords)
		{
			List<LocalizationLanguage> localizationLanguages =
				localizationSettings.configuration.languages.ToList();
			defaultLanguageSelectionIndex =
				localizationLanguages.FindIndex(lang => lang.Id == localizationSettings.DefaultLanguageId);

			_onChange.Invoke(localizationSettings);
		}

		public override void OnGUI(string searchContext)
		{
			bool changed = false;

			using (var changeScope = new EditorGUI.ChangeCheckScope())
			{
				_ = (LocalizationSettings) EditorGUILayout.ObjectField(
					"Localization Content",
					localizationSettings,
					typeof(LocalizationSettings),
					false);

				if (changeScope.changed)
				{
					//Debug.Log(
					//	$"Cannot change used {nameof(LocalizationSettings)} file. File must be located at \"{localizationSettings.DefaultAssetPath}\".");
				}
			}

			if (localizationSettings != null)
			{
				using (var changeScope = new EditorGUI.ChangeCheckScope())
				{
					List<LocalizationLanguage> localizationLanguages =
						localizationSettings.configuration.languages.ToList();
					string[] selectionOptions = localizationLanguages.Select(lang => lang.Id.ToString()).ToArray();
					defaultLanguageSelectionIndex = EditorGUILayout.Popup(
						"Default Language",
						defaultLanguageSelectionIndex,
						selectionOptions);

					if (changeScope.changed)
					{
						if (defaultLanguageSelectionIndex < 0)
						{
							localizationSettings.DefaultLanguageId = LanguageId.Invalid;
							EditorUtility.SetDirty(localizationSettings);
						}
						else
						{
							ILocalizationLanguage selectedLanguage =
								localizationLanguages[defaultLanguageSelectionIndex];
							localizationSettings.DefaultLanguageId = selectedLanguage.Id;
							EditorUtility.SetDirty(localizationSettings);
						}

						changed = true;
					}
				}
			}
			else
			{
				using (var disabledScope = new EditorGUI.DisabledScope(localizationSettings == null))
				{
					EditorGUILayout.TextField("Default Language", "NONE");
				}
			}

			if (changed)
			{
				_onChange.Invoke(localizationSettings);
			}
		}
	}
}
