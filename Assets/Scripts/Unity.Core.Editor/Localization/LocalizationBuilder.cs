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
	/// Provides functionality to edit the <see cref="LocalizationSettings"/>.
	/// </summary>
	public static class LocalizationBuilder
	{
		/// <summary>
		/// Called when the <see cref="LocalizationSettings"/> have changed.
		/// </summary>
		public static IEvent OnChange => _onChange;
		private static readonly MultiRegisterEvent _onChange = new MultiRegisterEvent();

		/// <summary>
		/// The <see cref="ILocalizationLanguage"/> used by default.
		/// </summary>
		/// <remarks>
		/// Usually this is not a valid language but some kind of debug language which provides interim localization defined by a developer.
		/// </remarks>
		public static ILocalizationLanguage DefaultLanguage =>
			(ILocalizationLanguage)_defaultLanguage ?? new EmptyLanguage();
		private static LocalizationLanguage _defaultLanguage;

		private static LanguageId _defaultLanguageId;
		private static LocalizationSettings _localizationSettings;

		static LocalizationBuilder()
		{
			if (LocalizationSettings.HasDefaultInstance)
			{
				Debug.Log($"{nameof(LocalizationBuilder)} loaded {nameof(LocalizationSettings)}.");

				Init(LocalizationSettings.DefaultInstance);
			}
			else
			{
				Debug.LogError($"{nameof(LocalizationBuilder)} failed to load {nameof(LocalizationSettings)}.");
			}

			LocalizationSettingsProvider.OnChange.Register(Init);
		}

		/// <summary>
		/// Creates a new <see cref="LocaKey"/> entry for each <see cref="LocalizationLanguage"/> in the used <see cref="LocalizationSettings"/>.
		/// </summary>
		/// <param name="newLocaKey">The key to add.</param>
		/// <param name="localizedDefaultText">The text stored as localization in for the <see cref="DefaultLanguage"/>.</param>
		public static void AddLocaKey(LocaKey newLocaKey, string localizedDefaultText = null)
		{
			if (_localizationSettings == null)
			{
				return;
			}

			bool isDirty = false;
			foreach (LocalizationLanguage language in _localizationSettings.configuration.languages)
			{
				LocalizationEntry localizationEntry = language.entries.Find(entry => entry.Key == newLocaKey);
				if (localizationEntry == null)
				{
					localizationEntry = new LocalizationEntry(newLocaKey);

					language.entries.Add(localizationEntry);

					isDirty = true;
				}

				if (language.Id == _defaultLanguageId)
				{
					localizationEntry.text = localizedDefaultText;
					isDirty = true;
				}
			}

			if (isDirty)
			{
				EditorUtility.SetDirty(_defaultLanguage);
			}
		}

		/// <summary>
		/// Changes the localized text of the <see cref="DefaultLanguage"/> for a given <see cref="LocaKey"/>.
		/// </summary>
		/// <returns>Indicates if the localization entry could be found and has changed successfully.</returns>
		public static bool UpdateLocalizedText(LocaKey locaKey, string localizedDefaultText)
		{
			if (_localizationSettings == null || _defaultLanguageId == LanguageId.Invalid)
			{
				return false;
			}

			LocalizationEntry localizationEntry = _defaultLanguage.entries.Find(entry => entry.Key == locaKey);
			if (localizationEntry == null)
			{
				return false;
			}

			localizationEntry.text = localizedDefaultText;

			EditorUtility.SetDirty(_defaultLanguage);

			return true;
		}

		private static void Init(LocalizationSettings localizationSettings)
		{
			_defaultLanguageId = localizationSettings.DefaultLanguageId;
			_defaultLanguage = localizationSettings.configuration != null
				                   ? localizationSettings.configuration.languages.First(
					                   lang => lang.Id == _defaultLanguageId)
				                   : null;
			_localizationSettings = localizationSettings;
		}

		private class EmptyLanguage : ILocalizationLanguage
		{
			/// <inheritdoc />
			public LanguageId Id { get; }

			/// <inheritdoc />
			public IEnumerable<ILocalizationEntry> Entries => Enumerable.Empty<ILocalizationEntry>();
		}
	}
}
