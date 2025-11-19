namespace Core.Localization
{
    /// <summary>
    /// Provides localized texts for given <see cref="LocaKey"/>s.
    /// </summary>
    public interface ILocalizer
    {
        /// <summary>
        /// Returns the localized text of the given <see cref="LocaKey"/>.
        /// </summary>
	    string GetLocalizedText(LocaKey key);
    }
}
