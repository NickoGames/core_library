namespace Core.Blueprints.Editor.Cache
{
	/// <summary>
	/// The cached value of the folding. It can be read and written and changes are cached automatically.
	/// </summary>
	public interface IFoldingCache
	{
		/// <summary>
		/// The caches folding value.
		/// </summary>
		bool IsUnfolded { get; set; }

		/// <summary>
		/// Gets the sub-cache for the given key.<br/>
		/// The sub-cache is linked to the parent cache.
		/// </summary>
		IFoldingCache GetSubCache(string key);
	}
}
