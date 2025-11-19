using System;

namespace Core.Localization
{
	/// <summary>
	/// Type-safe for a <see cref="ILocalizationEntry"/>. 
	/// </summary>
	[Serializable]
	public readonly struct LocaKey : IEquatable<LocaKey>
	{
		private readonly string key;

		public static readonly LocaKey Invalid = new LocaKey();

		public LocaKey(string key)
		{
			if (string.IsNullOrWhiteSpace(key))
			{
				throw new ArgumentOutOfRangeException(nameof(key), "Must not be null or whitespace.");
			}

			this.key = key;
		}

		public override bool Equals(object other)
		{
			return other is LocaKey otherKey && Equals(otherKey);
		}

		public bool Equals(LocaKey other)
		{
			return this == other;
		}

		public override int GetHashCode()
		{
			return key.GetHashCode();
		}

		public static bool operator ==(LocaKey a, LocaKey b)
		{
			return a.key == b.key;
		}

		public static bool operator !=(LocaKey a, LocaKey b)
		{
			return !(a == b);
		}

		public override string ToString()
		{
			return key;
		}

		public string StringValue => key;
	}
}
