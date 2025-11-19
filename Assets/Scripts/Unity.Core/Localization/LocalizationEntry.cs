using System;
using Core.Localization;
using UnityEngine;

namespace Unity.Core.Localization
{
	[Serializable]
	public class LocalizationEntry : ILocalizationEntry
	{
		public LocalizationEntry()
		{
			
		}

		public LocalizationEntry(LocaKey key, string text = null)
		{
			this.key = key.ToString();
			this.text = string.IsNullOrWhiteSpace(text)
				            ? string.Empty
				            : text;
		}

		/// <inheritdoc />
		public LocaKey Key => new LocaKey(key);
		[SerializeField]
		public string key;

		/// <inheritdoc />
		public string Text => text;
		[SerializeField]
		public string text;
	}
}
