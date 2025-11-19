namespace Core.Localization
{
    public interface ILocalizationEntry
    {
	    LocaKey Key { get; }

	    public string Text { get; }
    }
}
