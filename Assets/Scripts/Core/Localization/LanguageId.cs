using System;

namespace Core.Localization
{
	public readonly struct LanguageId : IEquatable<LanguageId>
	{
		private readonly string id;

		public static readonly LanguageId Invalid = new LanguageId();

		public static LanguageId FromString(string id)
		{
			return string.IsNullOrWhiteSpace(id)
				       ? Invalid
				       : new LanguageId(id);
		}

		private LanguageId(string id)
		{
			if (string.IsNullOrWhiteSpace(id))
			{
				throw new ArgumentOutOfRangeException(nameof(id), "Must not be null or whitespace.");
			}

			this.id = id;
		}

		public override bool Equals(object other)
		{
			return other is LanguageId otherId && Equals(otherId);
		}

		public bool Equals(LanguageId other)
		{
			return this == other;
		}

		public override int GetHashCode()
		{
			return id.GetHashCode();
		}

		public static bool operator ==(LanguageId a, LanguageId b)
		{
			return a.id == b.id;
		}

		public static bool operator !=(LanguageId a, LanguageId b)
		{
			return !(a == b);
		}

		public override string ToString()
		{
			return id;
		}
	}
}
