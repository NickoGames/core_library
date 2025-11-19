using System;

namespace Core.ECS.Systems
{
	/// <summary>
	///	An ecs system that can receive regular updates
	/// </summary>
	/// <typeparam name="TTime">The value type used for delta times.</typeparam>
	public interface IUpdateableSystem<in TTime> : ISystem
		where TTime : IComparable<TTime>, IEquatable<TTime>
	{ 
		void Update(TTime deltaTime);
	}
}
