using Core.Events;
using Unity.Core.View;
using UnityEngine;

namespace Unity.Core.Camera.Behaviour
{
	/// <summary>
	/// Base behaviour that provides <see cref="Configuration"/> and <see cref="State"/>.
	/// </summary>
	/// <typeparam name="TConfig">Behaviour configuration</typeparam>
	/// <typeparam name="TIConfig"></typeparam>
	/// <typeparam name="TState">Behaviour state</typeparam>
	public abstract class BaseCameraBehaviour<TConfig, TIConfig, TState> : GameObjectView, ICameraBehaviour
		where TConfig : TIConfig
		where TState : class, ICameraState, new()
	{
		/// <inheritdoc />
		public IEvent OnDisposal => onDisposal;
		private readonly MultiRegisterEvent onDisposal = new();
		
		public TIConfig Configuration => configuration;
		[SerializeField]
		private TConfig configuration;
		
		ICameraState ICameraBehaviour.CameraState => State;
		protected TState State { get; } = new();

		/// <inheritdoc />
		protected override void OnDispose()
		{
			onDisposal.Invoke();
		}

		/// <inheritdoc />
		public virtual void Enable() { }

		/// <inheritdoc />
		public virtual void Disable() { }

		/// <inheritdoc />
		public virtual void ValidateConfiguration() { }
	}
}
