using System;

namespace Core.ECS.States
{
	/// <summary>
	/// Type-safe id for <see cref="EcsState"/>s.
	/// </summary>
	[Serializable]
	public readonly struct EcsStateId : IEquatable<EcsStateId>
	{
		private readonly string id;

		public static readonly EcsStateId Invalid = new EcsStateId();

		public EcsStateId(string id)
		{
			if (string.IsNullOrEmpty(id))
			{
				throw new ArgumentException("Given EcsState Id must not be empty or null.");
			}

			this.id = id;
		}

		public bool Equals(EcsStateId other)
		{
			return id == other.id;
		}

		public override bool Equals(object other)
		{
			return other is EcsStateId otherId && Equals(otherId);
		}

		public override int GetHashCode()
		{
			return id != null ? id.GetHashCode() : 0;
		}

		public static bool operator ==(EcsStateId a, EcsStateId b)
		{
			return a.id == b.id;
		}

		public static bool operator !=(EcsStateId a, EcsStateId b)
		{
			return !(a == b);
		}

		public override string ToString()
		{
			return string.IsNullOrEmpty(id) ? "EcsStateId_Invalid" : $"{id}";
		}

		public string StringValue => id;
	}
}
