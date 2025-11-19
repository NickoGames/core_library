using System;

namespace Core.ECS.Systems
{
	/// <summary>
	/// An ecs system which can be initialized.
	/// </summary>
	public interface IInitializableSystem : ISystem
	{
		/// <summary>
		/// Initializes the system.
		/// </summary>
		/// <exception cref="InvalidOperationException">In case the system has already been initialized.</exception>
		void Initialize();
	}
}
