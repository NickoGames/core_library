using System;

namespace Core.States
{
	/// <inheritdoc cref="BaseStateContainer{TBaseState,TActivator}"/>
	internal interface IBaseStateContainer<out TBaseState> : IDisposable
		where TBaseState : class, IDisposable
	{
		public TBaseState StateInstance { get; }

		public void ExitState();
	}

	/// <summary>
	/// Derivations take care of entering and exiting states and hold active state instances.<br/>
	/// On entering the state, a state instance is requested by an activator.<br/>
	/// On exiting a state, the state instance is disposed.
	/// </summary>
	/// <typeparam name="TBaseState">The base type for all states defined by the <see cref="StateMachine{TBaseState}"/>.</typeparam>
	/// <typeparam name="TActivator">A <see cref="Func{T}"/> that provides a state instance.</typeparam>
	/// <remarks>
	/// For internal use of the <see cref="StateMachine{TBaseState}"/>.
	/// </remarks>
	internal abstract class BaseStateContainer<TBaseState, TActivator> : IBaseStateContainer<TBaseState>
		where TBaseState : class, IDisposable
	{
		public TBaseState StateInstance { get; protected set; }

		protected readonly TActivator activator;

		protected static string StateInstanceIsNullExceptionMessage = $"{nameof(StateInstance)} is null!";
		protected static string StateInstanceIsNotNullExceptionMessage = $"{nameof(StateInstance)} is not null!";
		protected static string ActivatorCreatedNullStateInstance =
			$"State {nameof(activator)} returned null {nameof(StateInstance)}!";

		protected BaseStateContainer(TActivator activator)
		{
			this.activator = activator ?? throw new ArgumentNullException(nameof(activator));
		}

		/// <inheritdoc />
		public void Dispose()
		{
			StateInstance?.Dispose();
			StateInstance = null;
		}

		public void ExitState()
		{
			if (StateInstance == null)
			{
				throw new InvalidOperationException(StateInstanceIsNullExceptionMessage);
			}

			try
			{
				StateInstance.Dispose();
			}
			finally
			{
				StateInstance = null;
			}
		}
	}

	/// <inheritdoc cref="BaseStateContainer{TBaseState,TActivator}"/>
	internal interface IStateContainer<out TBaseState> : IBaseStateContainer<TBaseState>
		where TBaseState : class, IDisposable
	{
		public void EnterState();
	}

	/// <inheritdoc cref="BaseStateContainer{TBaseState,TActivator}"/>
	internal sealed class StateContainer<TState, TBaseState>
		: BaseStateContainer<TBaseState, Func<TState>>, IStateContainer<TBaseState>
		where TState : TBaseState
		where TBaseState : class, IDisposable
	{
		public StateContainer(Func<TState> activator) : base(activator) { }

		public void EnterState()
		{
			if (StateInstance != null)
			{
				throw new InvalidOperationException(StateInstanceIsNotNullExceptionMessage);
			}

			StateInstance = activator.Invoke();

			if (StateInstance == null)
			{
				throw new InvalidOperationException(ActivatorCreatedNullStateInstance);
			}
		}
	}

	/// <inheritdoc cref="BaseStateContainer{TBaseState,TActivator}"/>
	internal interface IStateContainer<out TBaseState, in TArg0> : IBaseStateContainer<TBaseState>
		where TBaseState : class, IDisposable
	{
		public void EnterState(TArg0 arg0);
	}

	/// <inheritdoc cref="BaseStateContainer{TBaseState,TActivator}"/>
	internal sealed class StateContainer<TState, TBaseState, TArg0>
		: BaseStateContainer<TBaseState, Func<TArg0, TState>>, IStateContainer<TBaseState, TArg0>
		where TState : TBaseState
		where TBaseState : class, IDisposable
	{
		public StateContainer(Func<TArg0, TState> activator) : base(activator) { }

		public void EnterState(TArg0 arg0)
		{
			if (StateInstance != null)
			{
				throw new InvalidOperationException(StateInstanceIsNotNullExceptionMessage);
			}

			StateInstance = activator.Invoke(arg0);

			if (StateInstance == null)
			{
				throw new InvalidOperationException(ActivatorCreatedNullStateInstance);
			}
		}
	}

	/// <inheritdoc cref="BaseStateContainer{TBaseState,TActivator}"/>
	internal interface IStateContainer<out TBaseState, in TArg0, in TArg1> : IBaseStateContainer<TBaseState>
		where TBaseState : class, IDisposable
	{
		public void EnterState(TArg0 arg0, TArg1 arg1);
	}

	/// <inheritdoc cref="BaseStateContainer{TBaseState,TActivator}"/>
	internal sealed class StateContainer<TState, TBaseState, TArg0, TArg1>
		: BaseStateContainer<TBaseState, Func<TArg0, TArg1, TState>>, IStateContainer<TBaseState, TArg0, TArg1>
		where TState : TBaseState
		where TBaseState : class, IDisposable
	{
		public StateContainer(Func<TArg0, TArg1, TState> activator) : base(activator) { }

		public void EnterState(TArg0 arg0, TArg1 arg1)
		{
			if (StateInstance != null)
			{
				throw new InvalidOperationException(StateInstanceIsNotNullExceptionMessage);
			}

			StateInstance = activator.Invoke(arg0, arg1);

			if (StateInstance == null)
			{
				throw new InvalidOperationException(ActivatorCreatedNullStateInstance);
			}
		}
	}

	/// <inheritdoc cref="BaseStateContainer{TBaseState,TActivator}"/>
	internal interface IStateContainer<out TBaseState, in TArg0, in TArg1, in TArg2> : IBaseStateContainer<TBaseState>
		where TBaseState : class, IDisposable
	{
		public void EnterState(TArg0 arg0, TArg1 arg1, TArg2 arg2);
	}

	/// <inheritdoc cref="BaseStateContainer{TBaseState,TActivator}"/>
	internal sealed class StateContainer<TState, TBaseState, TArg0, TArg1, TArg2>
		: BaseStateContainer<TBaseState, Func<TArg0, TArg1, TArg2, TState>>,
		  IStateContainer<TBaseState, TArg0, TArg1, TArg2>
		where TState : TBaseState
		where TBaseState : class, IDisposable
	{
		public StateContainer(Func<TArg0, TArg1, TArg2, TState> activator) : base(activator) { }

		public void EnterState(TArg0 arg0, TArg1 arg1, TArg2 arg2)
		{
			if (StateInstance != null)
			{
				throw new InvalidOperationException(StateInstanceIsNotNullExceptionMessage);
			}

			StateInstance = activator.Invoke(arg0, arg1, arg2);

			if (StateInstance == null)
			{
				throw new InvalidOperationException(ActivatorCreatedNullStateInstance);
			}
		}
	}

	/// <inheritdoc cref="BaseStateContainer{TBaseState,TActivator}"/>
	internal interface IStateContainer<out TBaseState, in TArg0, in TArg1, in TArg2, in TArg3>
		: IBaseStateContainer<TBaseState>
		where TBaseState : class, IDisposable
	{
		public void EnterState(TArg0 arg0, TArg1 arg1, TArg2 arg2, TArg3 arg3);
	}

	/// <inheritdoc cref="BaseStateContainer{TBaseState,TActivator}"/>
	internal sealed class StateContainer<TState, TBaseState, TArg0, TArg1, TArg2, TArg3>
		: BaseStateContainer<TBaseState, Func<TArg0, TArg1, TArg2, TArg3, TState>>,
		  IStateContainer<TBaseState, TArg0, TArg1, TArg2, TArg3>
		where TState : TBaseState
		where TBaseState : class, IDisposable
	{
		public StateContainer(Func<TArg0, TArg1, TArg2, TArg3, TState> activator) : base(activator) { }

		public void EnterState(TArg0 arg0, TArg1 arg1, TArg2 arg2, TArg3 arg3)
		{
			if (StateInstance != null)
			{
				throw new InvalidOperationException(StateInstanceIsNotNullExceptionMessage);
			}

			StateInstance = activator.Invoke(arg0, arg1, arg2, arg3);

			if (StateInstance == null)
			{
				throw new InvalidOperationException(ActivatorCreatedNullStateInstance);
			}
		}
	}
}
