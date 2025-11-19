using System;

// ReSharper disable UnusedTypeParameter - Reason: TState is required for type deduction in StateMachine<>.

namespace Core.States
{
	/// <remarks>
	/// Required for internal <see cref="StateMachine{TBaseState}"/> usage.
	/// </remarks>
	public interface IBaseStateHandle { };

	/// <summary>
	/// Created by <see cref="StateMachine{TBaseState}.AddState{TState}"/>.<br/>
	/// Can be used to change to the represented state.
	/// </summary>
	/// <remarks>
	/// NOTE: An implementation as a struct would require tons of boilerplate.<br/>
	///           Because state handles are created very rarely I decided against it.
	/// </remarks>
	/// <typeparam name="TBaseState">The base type for all states defined by the <see cref="StateMachine{TBaseState}"/>.</typeparam>
	public abstract class StateHandle<TBaseState>
		where TBaseState : class, IDisposable
	{
		protected internal readonly StateMachine<TBaseState> stateMachine;

		protected StateHandle(StateMachine<TBaseState> stateMachine)
		{
			this.stateMachine = stateMachine;
		}
	}

	/// <inheritdoc cref="StateHandle{TBaseState}"/>
	public interface IStateHandle : IBaseStateHandle
	{
		public void ChangeToState();
	}

	/// <inheritdoc cref="StateHandle{TBaseState}"/>
	/// <typeparam name="TState">The type of the state.</typeparam>
	/// <typeparam name="TBaseState">The base type for all states defined by the <see cref="StateMachine{TBaseState}"/>.</typeparam>
	public sealed class StateHandle<TState, TBaseState> : StateHandle<TBaseState>, IStateHandle
		where TState : TBaseState
		where TBaseState : class, IDisposable
	{
		public StateHandle(StateMachine<TBaseState> stateMachine) : base(stateMachine) { }

		/// <inheritdoc cref="StateMachine{TBaseState}.ChangeToState{TState}"/>
		public void ChangeToState()
		{
			stateMachine.ChangeToState(this);
		}
	}

	/// <inheritdoc cref="StateHandle{TBaseState}"/>
	public interface IStateHandle<in TArg0> : IBaseStateHandle
	{
		public void ChangeToState(TArg0 arg0);
	}

	/// <inheritdoc cref="StateHandle{TState,TBaseState}"/>
	public sealed class StateHandle<TState, TBaseState, TArg0> : StateHandle<TBaseState>, IStateHandle<TArg0>
		where TState : TBaseState
		where TBaseState : class, IDisposable
	{
		public StateHandle(StateMachine<TBaseState> stateMachine) : base(stateMachine) { }

		/// <inheritdoc cref="StateMachine{TBaseState}.ChangeToState{TArg0}"/>
		public void ChangeToState(TArg0 arg0)
		{
			stateMachine.ChangeToState(this, arg0);
		}
	}

	/// <inheritdoc cref="StateHandle{TBaseState}"/>
	public interface IStateHandle<in TArg0, in TArg1> : IBaseStateHandle
	{
		public void ChangeToState(TArg0 arg0, TArg1 arg1);
	}

	/// <inheritdoc cref="StateHandle{TState,TBaseState}"/>
	public sealed class StateHandle<TState, TBaseState, TArg0, TArg1>
		: StateHandle<TBaseState>, IStateHandle<TArg0, TArg1>
		where TState : TBaseState
		where TBaseState : class, IDisposable
	{
		public StateHandle(StateMachine<TBaseState> stateMachine) : base(stateMachine) { }

		/// <inheritdoc cref="StateMachine{TBaseState}.ChangeToState{TArg0,TArg1}"/>
		public void ChangeToState(TArg0 arg0, TArg1 arg1)
		{
			stateMachine.ChangeToState(this, arg0, arg1);
		}
	}

	/// <inheritdoc cref="StateHandle{TBaseState}"/>
	public interface IStateHandle<in TArg0, in TArg1, in TArg2> : IBaseStateHandle
	{
		public void ChangeToState(TArg0 arg0, TArg1 arg1, TArg2 arg2);
	}

	/// <inheritdoc cref="StateHandle{TState,TBaseState}"/>
	public sealed class StateHandle<TState, TBaseState, TArg0, TArg1, TArg2>
		: StateHandle<TBaseState>, IStateHandle<TArg0, TArg1, TArg2>
		where TState : TBaseState
		where TBaseState : class, IDisposable
	{
		public StateHandle(StateMachine<TBaseState> stateMachine) : base(stateMachine) { }

		/// <inheritdoc cref="StateMachine{TBaseState}.ChangeToState{TArg0,TArg1,TArg2}"/>
		public void ChangeToState(TArg0 arg0, TArg1 arg1, TArg2 arg2)
		{
			stateMachine.ChangeToState(this, arg0, arg1, arg2);
		}
	}

	/// <inheritdoc cref="StateHandle{TBaseState}"/>
	public interface IStateHandle<in TArg0, in TArg1, in TArg2, in TArg3> : IBaseStateHandle
	{
		public void ChangeToState(TArg0 arg0, TArg1 arg1, TArg2 arg2, TArg3 arg3);
	}

	/// <inheritdoc cref="StateHandle{TState,TBaseState}"/>
	public sealed class StateHandle<TState, TBaseState, TArg0, TArg1, TArg2, TArg3>
		: StateHandle<TBaseState>, IStateHandle<TArg0, TArg1, TArg2, TArg3>
		where TState : TBaseState
		where TBaseState : class, IDisposable
	{
		public StateHandle(StateMachine<TBaseState> stateMachine) : base(stateMachine) { }

		/// <inheritdoc cref="StateMachine{TBaseState}.ChangeToState{TArg0,TArg1,TArg2}"/>
		public void ChangeToState(TArg0 arg0, TArg1 arg1, TArg2 arg2, TArg3 arg3)
		{
			stateMachine.ChangeToState(this, arg0, arg1, arg2, arg3);
		}
	}
}
