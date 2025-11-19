using System;
using System.Collections.Generic;
using System.Linq;

namespace Core.Localization
{
	/// <summary>
	/// Creates text output from a given <see cref="LocaKey"/>.
	/// </summary>
	public delegate string LocaKeySolver(LocaKey key);

	/// <inheritdoc />
	public class Localizer : ILocalizer
	{
		public LanguageId UsedLanguage
		{
			get => usedLanguage;
			set
			{
				if (!languagesById.ContainsKey(value))
				{
					throw new ArgumentException($"Language ({value}) is not defined.");
				}
				usedLanguage = value;
			}
		}
		private LanguageId usedLanguage;

		private readonly Dictionary<LanguageId, Language> languagesById;
		private readonly LocaKeySolver missingLocaKeySolver;

		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="languages">The languages available for this instance.</param>
		/// <param name="usedLanguage">The language used for localization.</param>
		/// <param name="missingLocaKeySolver">Used to create a text output if no localization is available for a given <see cref="LocaKey"/>.</param>
		/// <exception cref="ArgumentNullException">Thrown if any given parameter is null.</exception>
		/// <exception cref="ArgumentException">Thrown if the given <see cref="usedLanguage"/> is not defined in the given <see cref="languages"/>.</exception>
		public Localizer(
			IEnumerable<ILocalizationLanguage> languages,
			LanguageId usedLanguage,
			LocaKeySolver missingLocaKeySolver)
		{
			if (languages == null)
			{
				throw new ArgumentNullException(nameof(languages));
			}

			languagesById = languages.ToDictionary(lang => lang.Id, lang => new Language(lang));

			UsedLanguage = usedLanguage;

			this.missingLocaKeySolver =
				missingLocaKeySolver ?? throw new ArgumentNullException(nameof(missingLocaKeySolver));
		}

		/// <inheritdoc />
		public string GetLocalizedText(LocaKey key)
		{
			if (languagesById.TryGetValue(UsedLanguage, out Language language))
			{
				if (language.TryGetLocalizedText(key, out string text))
				{
					return text;
				}
			}

			return missingLocaKeySolver(key);
		}

		private class Language
		{
			private readonly Dictionary<LocaKey, string> textsByKey;

			public Language(ILocalizationLanguage locaLanguage)
			{
				textsByKey = locaLanguage.Entries.ToDictionary(entry => entry.Key, entry => entry.Text);
			}

			public bool TryGetLocalizedText(LocaKey key, out string text)
			{
				return textsByKey.TryGetValue(key, out text);
			}
		}
	}
}
