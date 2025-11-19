using System.Collections.Generic;
using Core.ECS.Systems;

namespace Core.ECS
{
	/// <summary>
	/// Provides access to systems.
	/// </summary>
    public interface ISystemAccessor
    {
		IEnumerable<ISystem> Systems { get; }

	    TSystem GetSystem<TSystem>() where TSystem : class, ISystem;
	}
}
