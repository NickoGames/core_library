using System;

namespace Core.ECS
{
	/// <summary>
	/// Type-safe id for an <see cref="Entity"/>.
	/// </summary>
	public readonly struct EntityId : IEquatable<EntityId>
	{
		public uint UIntValue => id;

		private readonly uint id;

		public static readonly EntityId Invalid = new EntityId();

		public EntityId(uint id)
		{
			if (id == 0)
			{
				throw new ArgumentOutOfRangeException(nameof(id), $"Given id value for the {nameof(EntityId)} must not be zero.");
			}

			this.id = id;
		}

		public override bool Equals(object other)
		{
			return other is EntityId otherId && Equals(otherId);
		}

		public bool Equals(EntityId other)
		{
			return this == other;
		}

		public override int GetHashCode()
		{
			return id.GetHashCode();
		}

		public static bool operator ==(EntityId a, EntityId b)
		{
			return a.id == b.id;
		}

		public static bool operator !=(EntityId a, EntityId b)
		{
			return !(a == b);
		}

		public override string ToString()
		{
			return this == Invalid
				       ? $"{nameof(Invalid)}"
				       : $"{id}";
		}
	}
}
