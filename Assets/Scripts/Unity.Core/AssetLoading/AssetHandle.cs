using System;

namespace Unity.Core.AssetLoading
{
    public readonly struct AssetHandle : IEquatable<AssetHandle>, IDisposable
    {
	    private readonly uint id;

	    /// <summary>
	    /// The instance responsible to release the respective view.
	    /// </summary>
	    /// <remarks>
	    /// A <see cref="WeakReference"/> could be used here, but that would create additional garbage with each loaded view.
	    /// </remarks>
	    private readonly IAssetReleaser releaser;

	    private static uint _inc;

	    /// <summary>
	    /// Default value that can be used to check if an instance is valid.
	    /// </summary>
	    public static readonly AssetHandle Invalid = new AssetHandle();

	    internal static AssetHandle New(IAssetReleaser releaser)
	    {
		    if (_inc == uint.MaxValue)
		    {
			    throw new OverflowException($"Reached identifier limit for {nameof(AssetHandle)}.");
		    }

		    return new AssetHandle(++_inc, releaser);
	    }

	    private AssetHandle(uint id, IAssetReleaser releaser)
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
		    return other is AssetHandle otherHandle && Equals(otherHandle);
	    }

	    public bool Equals(AssetHandle other)
	    {
		    return this == other;
	    }

	    public override int GetHashCode()
	    {
		    return id.GetHashCode();
	    }

	    public static bool operator ==(AssetHandle a, AssetHandle b)
	    {
		    return a.id == b.id;
	    }

	    public static bool operator !=(AssetHandle a, AssetHandle b)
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
		    releaser?.ReleaseAsset(this);
	    }
    }
}
