using System.Collections.Generic;
using Core.Localization;
using UnityEngine;

namespace Unity.Core.Localization
{
	public interface ILocalizationConfiguration
	{
		public IEnumerable<ILocalizationLanguage> Languages { get; }
	}

	[CreateAssetMenu(fileName = nameof(LocalizationConfiguration), menuName = "Configurations/Localization")]
	public class LocalizationConfiguration : ScriptableObject, ILocalizationConfiguration
	{
	    // TODO: replace this and use asset references as soon as asset loading is in place
	    public IEnumerable<ILocalizationLanguage> Languages => languages;
	    [SerializeField]
	    public List<LocalizationLanguage> languages;
    }
}
