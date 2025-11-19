using System;

namespace Unity.Core.View
{
	/// <summary>
	/// Represents a request operation initiated at an <see cref="IViewReleaser"/>.
	/// </summary>
	public readonly struct ViewHandle : IEquatable<ViewHandle>, IDisposable
	{
		private readonly uint id;

		/// <summary>
		/// The instance responsible to release the respective view.
		/// </summary>
		/// <remarks>
		/// A <see cref="WeakReference"/> could be used here, but that would create additional garbage with each loaded view.
		/// </remarks>
		private readonly IViewReleaser releaser;

		private static uint _inc;

		/// <summary>
		/// Default value that can be used to check if an instance is valid.
		/// </summary>
		public static readonly ViewHandle Invalid = new ViewHandle();

		internal static ViewHandle New(IViewReleaser releaser)
		{
			if (_inc == uint.MaxValue)
			{
				throw new OverflowException($"Reached identifier limit for {nameof(ViewHandle)}.");
			}

			return new ViewHandle(++_inc, releaser);
		}

		private ViewHandle(uint id, IViewReleaser releaser)
		{
			if (id == 0)
			{
				throw new ArgumentOutOfRangeException(nameof(id), "Must not be zero.");
			}

			if (releaser == null)
			{
				throw new ArgumentNullException(nameof(releaser));
			}

			this.id = id;
			this.releaser = releaser;
		}
		
		public override bool Equals(object other)
		{
			return other is ViewHandle otherId && Equals(otherId);
		}

		public bool Equals(ViewHandle other)
		{
			return this == other;
		}

		public override int GetHashCode()
		{
			return id.GetHashCode();
		}

		public static bool operator ==(ViewHandle a, ViewHandle b)
		{
			return a.id == b.id;
		}

		public static bool operator !=(ViewHandle a, ViewHandle b)
		{
			return !(a == b);
		}

		public override string ToString()
		{
			return this == Invalid
				       ? $"({nameof(Invalid)})"
				       : $"({id})";
		}

		/// <inheritdoc />
		public void Dispose()
		{
			releaser?.ReleaseView(this);
		}
	}
}
