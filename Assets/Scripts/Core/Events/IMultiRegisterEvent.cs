namespace Core.Events
{
	/// <inheritdoc />
	public interface IMultiRegisterEvent : IEvent { }

	/// <inheritdoc />
	public interface IMultiRegisterEvent<out TArg0> : IEvent<TArg0> { }

	/// <inheritdoc />
	public interface IMultiRegisterEvent<out TArg0, out TArg1> : IEvent<TArg0, TArg1> { }

	/// <inheritdoc />
	public interface IMultiRegisterEvent<out TArg0, out TArg1, out TArg2> : IEvent<TArg0, TArg1, TArg2> { }

	/// <inheritdoc />
	public interface IMultiRegisterEvent<out TArg0, out TArg1, out TArg2, out TArg3>
		: IEvent<TArg0, TArg1, TArg2, TArg3> { }
}
