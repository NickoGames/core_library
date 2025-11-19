using System.Collections.Generic;

namespace Core.Localization
{
    public interface ILocalizationLanguage
    {
        LanguageId Id { get; }

        IEnumerable<ILocalizationEntry> Entries { get; }
    }
}
