using System.Collections.Generic;

namespace Core.Blueprints.Editor.Cache
{
	/// <inheritdoc cref="IFoldingCache"/>>
	public class FoldingCache : IFoldingCache
	{
		private readonly Dictionary<string, IFoldingCache> subCaches = new();

		/// <inheritdoc />
		public bool IsUnfolded { get; set; }

		/// <inheritdoc />
		public IFoldingCache GetSubCache(string key)
		{
			if (subCaches.TryGetValue(key, out IFoldingCache subCache))
			{
				return subCache;
			}

			subCache = new FoldingCache();
			subCaches.Add(key, subCache);

			return subCache;
		}
	}
}
