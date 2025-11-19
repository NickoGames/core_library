using System;
using Core.Extensions;

namespace Core.Blueprints
{
	/// <summary>
	/// Type-safe id for a variation of an <see cref="IBlueprint"/>.
	/// </summary>
	public readonly struct VariantId : IEquatable<VariantId>
	{
		private readonly string id;

		public static readonly VariantId Invalid = new VariantId();

		public VariantId(string id)
		{
			if (string.IsNullOrEmpty(id))
			{
				throw new ArgumentException("Given Variant id must not be empty or null.");
			}

			this.id = id;
		}

		public bool Equals(VariantId other)
		{
			return id == other.id;
		}

		public override bool Equals(object other)
		{
			return other is VariantId otherId && Equals(otherId);
		}

		public override int GetHashCode()
		{
			return id != null ? id.GetHashCodeStable() : 0;
		}

		public static bool operator ==(VariantId a, VariantId b)
		{
			return a.id == b.id;
		}

		public static bool operator !=(VariantId a, VariantId b)
		{
			return !(a == b);
		}

		public override string ToString()
		{
			return string.IsNullOrEmpty(id) ? "VariantId_Invalid" : $"VariantId_{id}";
		}

		public string StringValue => id;
	}
}
