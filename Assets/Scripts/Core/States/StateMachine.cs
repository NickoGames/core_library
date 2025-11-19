using System;
using System.Collections.Generic;

namespace Core.States
{
	/// <summary>
	///     A state machine that supports lifetime control for states and type-safe state changes.<br/>
	///     Does not restrict changes between states in any way.
	/// </summary>
	/// <example>
	///     Define all states by providing an activator that can provide the state instance.
	///     <code>
	///		var pingStateHandle = AddState(() => new PingState());
	///		var pongStateHandle = AddState((bool isFinalPong) => new PongState(isFinalPong));
	///     </code>
	///     Start using the state machine by changing to a state the first time.<br/>
	///	    Use the state handles, provided by AddState, to change between states.
	///     <code>
	///		pingStateHandle.ChangeToState();
	///     </code>
	/// </example>
	/// <remarks>
	///     An activator that must be given when a state is added, is called whenever the state is entered.<br/>
	///     The state instance provided by the activator will be disposed whenever the state is exited.
	/// </remarks>
	/// <typeparam name="TBaseState">
	///     A base class or interface for all states. This restriction is only of interest if you plan to access and use the <see cref="CurrentState"/>.
	/// </typeparam>
	public class StateMachine<TBaseState> : IDisposable where TBaseState : class, IDisposable
	{
		/// <summary>
		/// Access to the current state of the state machine.<br/>
		/// This value will be changed internally when the state machine enters a new state.
		/// </summary>
		/// <remarks>Is <c>null</c> if the state machine is not in a valid state. E.g. before it enters the very first state.</remarks>
		public TBaseState CurrentState
		{
			get => currentStateContainer?.StateInstance;
		}
		private IBaseStateContainer<TBaseState> currentStateContainer;

		private readonly IDictionary<IBaseStateHandle, IBaseStateContainer<TBaseState>> stateContainersByHandle =
			new Dictionary<IBaseStateHandle, IBaseStateContainer<TBaseState>>();

		/// <summary>
		/// Indicates if a state change is currently in progress.<br/>
		/// A call to <see cref="ChangeToState{T}"/>, while a state change is already in progress, will result in an <see cref="InvalidOperationException"/>.
		/// </summary>
		private bool isChangingStates;

		private const string StateHandleDoesNotBelongToThisStateMachineExceptionMessage =
			"Given state handle does not belong to this state machine.";
		private const string TryToChangeStatesDuringStateChangeExceptionMessage =
			"Not allowed to change states while a state change is in progress.";

		/// <inheritdoc />
		public void Dispose()
		{
			OnDispose();

			currentStateContainer?.Dispose();
			currentStateContainer = null;

			stateContainersByHandle.Clear();
		}

		/// <summary>
		/// Substitute for a proper destructor (or Unity OnDestroy).
		/// </summary>
		protected virtual void OnDispose() { }

#region AddState
		/// <summary>
		/// Add a state to the state machine.
		/// </summary>
		/// <param name="activator">Must provide the state instance whenever the state is entered. (The instance will be disposed when the state is exited.)</param>
		/// <returns>A handle that can be used to change to the state.</returns>
		/// <exception cref="ArgumentNullException">Thrown, if <see cref="activator"/> is <c>null</c>.</exception>
		public IStateHandle AddState<TState>(Func<TState> activator)
			where TState : TBaseState
		{
			var stateHandle = new StateHandle<TState, TBaseState>(this);
			var stateContainer = new StateContainer<TState, TBaseState>(activator);

			stateContainersByHandle.Add(stateHandle, stateContainer);

			return stateHandle;
		}

		/// <inheritdoc cref="AddState{TState}"/>
		public IStateHandle<TArg0> AddState<TArg0, TState>(Func<TArg0, TState> activator)
			where TState : TBaseState
		{
			var stateHandle = new StateHandle<TState, TBaseState, TArg0>(this);
			var stateContainer = new StateContainer<TState, TBaseState, TArg0>(activator);

			stateContainersByHandle.Add(stateHandle, stateContainer);

			return stateHandle;
		}

		/// <inheritdoc cref="AddState{TState}"/>
		public IStateHandle<TArg0, TArg1> AddState<TArg0, TArg1, TState>(Func<TArg0, TArg1, TState> activator)
			where TState : TBaseState
		{
			var stateHandle = new StateHandle<TState, TBaseState, TArg0, TArg1>(this);
			var stateContainer = new StateContainer<TState, TBaseState, TArg0, TArg1>(activator);

			stateContainersByHandle.Add(stateHandle, stateContainer);

			return stateHandle;
		}

		/// <inheritdoc cref="AddState{TState}"/>
		public StateHandle<TState, TBaseState, TArg0, TArg1, TArg2> AddState<TArg0, TArg1, TArg2, TState>(
			Func<TArg0, TArg1, TArg2, TState> activator)
			where TState : TBaseState
		{
			var stateHandle = new StateHandle<TState, TBaseState, TArg0, TArg1, TArg2>(this);
			var stateContainer = new StateContainer<TState, TBaseState, TArg0, TArg1, TArg2>(activator);

			stateContainersByHandle.Add(stateHandle, stateContainer);

			return stateHandle;
		}

		/// <inheritdoc cref="AddState{TState}"/>
		public StateHandle<TState, TBaseState, TArg0, TArg1, TArg2, TArg3> AddState<TArg0, TArg1, TArg2, TArg3, TState>(
			Func<TArg0, TArg1, TArg2, TArg3, TState> activator)
			where TState : TBaseState
		{
			var stateHandle = new StateHandle<TState, TBaseState, TArg0, TArg1, TArg2, TArg3>(this);
			var stateContainer = new StateContainer<TState, TBaseState, TArg0, TArg1, TArg2, TArg3>(activator);

			stateContainersByHandle.Add(stateHandle, stateContainer);

			return stateHandle;
		}
#endregion AddState

#region ChangeToState
		/// <summary>
		/// Enters the state associated with the given handle.<br/>
		/// This will cause the provided activator to be invoked to retrieve an instance of the state.<br/>
		/// If already in a state, the current state is disposed beforehand.
		/// </summary>
		/// <param name="stateHandle">The handle that was returned by <see cref="AddState{TState}"/>.</param>
		/// <exception cref="ArgumentNullException">Thrown, if <see cref="stateHandle"/> is <c>null</c>.</exception>
		/// <exception cref="ArgumentException">Thrown, if the given <see cref="stateHandle"/> does not belong to this state machine instance.</exception>
		/// <exception cref="InvalidOperationException">Thrown, if a state change is already in progress.</exception>
		public void ChangeToState(IStateHandle stateHandle)
		{
			ValidateStateChange(stateHandle);

			try
			{
				isChangingStates = true;

				try
				{
					ExitCurrentState();
				}
				finally
				{
					EnterState(stateHandle);
				}
			}
			finally
			{
				isChangingStates = false;
			}
		}

		/// <inheritdoc cref="ChangeToState"/>
		public void ChangeToState<TArg0>(IStateHandle<TArg0> stateHandle, TArg0 arg0)
		{
			ValidateStateChange(stateHandle);

			try
			{
				isChangingStates = true;

				try
				{
					ExitCurrentState();
				}
				finally
				{
					EnterState(stateHandle, arg0);
				}
			}
			finally
			{
				isChangingStates = false;
			}
		}

		/// <inheritdoc cref="ChangeToState"/>
		public void ChangeToState<TArg0, TArg1>(IStateHandle<TArg0, TArg1> stateHandle, TArg0 arg0, TArg1 arg1)
		{
			ValidateStateChange(stateHandle);

			try
			{
				isChangingStates = true;

				try
				{
					ExitCurrentState();
				}
				finally
				{
					EnterState(stateHandle, arg0, arg1);
				}
			}
			finally
			{
				isChangingStates = false;
			}
		}

		/// <inheritdoc cref="ChangeToState"/>
		public void ChangeToState<TArg0, TArg1, TArg2, TArg3>(
			IStateHandle<TArg0, TArg1, TArg2, TArg3> stateHandle,
			TArg0 arg0,
			TArg1 arg1,
			TArg2 arg2,
			TArg3 arg3)
		{
			ValidateStateChange(stateHandle);

			try
			{
				isChangingStates = true;

				try
				{
					ExitCurrentState();
				}
				finally
				{
					EnterState(stateHandle, arg0, arg1, arg2, arg3);
				}
			}
			finally
			{
				isChangingStates = false;
			}
		}

		/// <inheritdoc cref="ChangeToState"/>
		public void ChangeToState<TArg0, TArg1, TArg2>(
			IStateHandle<TArg0, TArg1, TArg2> stateHandle,
			TArg0 arg0,
			TArg1 arg1,
			TArg2 arg2)
		{
			ValidateStateChange(stateHandle);

			try
			{
				isChangingStates = true;

				try
				{
					ExitCurrentState();
				}
				finally
				{
					EnterState(stateHandle, arg0, arg1, arg2);
				}
			}
			finally
			{
				isChangingStates = false;
			}
		}
#endregion ChangeToState

#region EnterState
		private void EnterState(IStateHandle stateHandle)
		{
			var stateContainer = GetContainerInternal<IStateContainer<TBaseState>>(stateHandle);

			stateContainer.EnterState();

			currentStateContainer = stateContainer;
		}

		private void EnterState<TArg0>(IStateHandle<TArg0> stateHandle, TArg0 arg0)
		{
			var stateContainer = GetContainerInternal<IStateContainer<TBaseState, TArg0>>(stateHandle);

			stateContainer.EnterState(arg0);

			currentStateContainer = stateContainer;
		}

		private void EnterState<TArg0, TArg1>(
			IStateHandle<TArg0, TArg1> stateHandle,
			TArg0 arg0,
			TArg1 arg1)
		{
			var stateContainer = GetContainerInternal<IStateContainer<TBaseState, TArg0, TArg1>>(stateHandle);

			stateContainer.EnterState(arg0, arg1);

			currentStateContainer = stateContainer;
		}

		private void EnterState<TArg0, TArg1, TArg2>(
			IStateHandle<TArg0, TArg1, TArg2> stateHandle,
			TArg0 arg0,
			TArg1 arg1,
			TArg2 arg2)
		{
			var stateContainer = GetContainerInternal<IStateContainer<TBaseState, TArg0, TArg1, TArg2>>(stateHandle);

			stateContainer.EnterState(arg0, arg1, arg2);

			currentStateContainer = stateContainer;
		}

		private void EnterState<TArg0, TArg1, TArg2, TArg3>(
			IStateHandle<TArg0, TArg1, TArg2, TArg3> stateHandle,
			TArg0 arg0,
			TArg1 arg1,
			TArg2 arg2,
			TArg3 arg3)
		{
			var stateContainer = GetContainerInternal<IStateContainer<TBaseState, TArg0, TArg1, TArg2, TArg3>>(stateHandle);

			stateContainer.EnterState(arg0, arg1, arg2, arg3);

			currentStateContainer = stateContainer;
		}
#endregion EnterState

		private void ExitCurrentState()
		{
			try
			{
				currentStateContainer?.ExitState();
			}
			finally
			{
				currentStateContainer = null;
			}
		}

		private void ValidateStateChange(IBaseStateHandle stateHandle)
		{
			if (stateHandle == null)
			{
				throw new ArgumentNullException(nameof(stateHandle));
			}

			var typedStateHandle = stateHandle as StateHandle<TBaseState>;
			if (typedStateHandle?.stateMachine != this)
			{
				throw new ArgumentException(
					StateHandleDoesNotBelongToThisStateMachineExceptionMessage,
					nameof(stateHandle));
			}
			if (isChangingStates)
			{
				throw new InvalidOperationException(TryToChangeStatesDuringStateChangeExceptionMessage);
			}
		}

		private TContainer GetContainerInternal<TContainer>(IBaseStateHandle stateHandle)
			where TContainer : IBaseStateContainer<TBaseState>
		{
			if (!stateContainersByHandle.TryGetValue(
				    stateHandle,
				    out IBaseStateContainer<TBaseState> newStateContainer))
			{
				throw new ArgumentException("Unknown state handle.", nameof(stateHandle));
			}

			return (TContainer) newStateContainer;
		}
	}
}
