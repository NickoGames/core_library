using System;
using Core.Extensions;

namespace Core.Blueprints
{
	/// <summary>
	/// Type-safe id for <see cref="IBlueprint"/>s.
	/// </summary>
	public readonly struct BlueprintId : IEquatable<BlueprintId>
	{
		private readonly string id;

		public static readonly BlueprintId Invalid = new BlueprintId();

		public BlueprintId(string id)
		{
			if (string.IsNullOrEmpty(id))
			{
				throw new ArgumentException($"Given id value for the {nameof(BlueprintId)} must not be empty or null.");
			}

			if (id == nameof(Invalid))
			{
				throw new ArgumentException(
					$"Given id value for the {nameof(BlueprintId)} cannot be BlueprintId.{nameof(Invalid)}.");
			}

			this.id = id;
		}

		public bool Equals(BlueprintId other)
		{
			return id == other.id;
		}

		public override bool Equals(object other)
		{
			return other is BlueprintId otherId && Equals(otherId);
		}

		public override int GetHashCode()
		{
			return id != null ? id.GetHashCodeStable() : 0;
		}

		public static bool operator ==(BlueprintId a, BlueprintId b)
		{
			return a.id == b.id;
		}

		public static bool operator !=(BlueprintId a, BlueprintId b)
		{
			return !(a == b);
		}

		public override string ToString()
		{
			return string.IsNullOrEmpty(id) ? "BlueprintId_Invalid" : $"BlueprintId_{id}";
		}

		public string StringValue => id;
	}
}
