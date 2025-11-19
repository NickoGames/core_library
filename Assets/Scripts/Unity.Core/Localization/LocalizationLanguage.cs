using System.Collections.Generic;
using Core.Localization;
using UnityEngine;

namespace Unity.Core.Localization
{
	[CreateAssetMenu(menuName = "Scriptable Objects/LocalizationLanguage")]
	public class LocalizationLanguage : ScriptableObject, ILocalizationLanguage
	{
		/// <inheritdoc />
		public LanguageId Id => LanguageId.FromString(languageId);
		[SerializeField]
		public string languageId;

		/// <inheritdoc />
		public IEnumerable<ILocalizationEntry> Entries => entries;
		[SerializeField]
		public List<LocalizationEntry> entries;
	}
}
