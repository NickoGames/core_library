namespace Core.ECS.Components
{
	/// <summary>
	/// Default interface for ecs components granting access to the <see cref="Entity"/> the component belongs to.
	/// </summary>
	public interface IComponent
	{
		/// <summary>
		/// The <see cref="Entity"/> this component belongs to.
		/// </summary>
		Entity Entity { get; }
	}
}
