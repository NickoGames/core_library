using System;
using Core.Collections;
using Core.Updating;
using Unity.Core.Camera.Behaviour;
using Unity.Core.Camera.Transition;
using UnityEngine;
using ILogger = Core.Logging.ILogger;

namespace Unity.Core.Camera
{
	/// <summary>
	/// Manages the active <see cref="ICameraBehaviour"/> and <see cref="ICameraTransition"/>.
	/// </summary>
	public class CameraSystem : ICameraSystem, IUpdateable, IDisposable
	{
		public UnityEngine.Camera Camera => cameraProvider?.Camera;

		private ICameraProvider cameraProvider;
		private ICameraBehaviour activeBehaviour;
		private ICameraTransition activeTransition;
		private bool inBehaviourTransition;
		
		private readonly ILogger logger;
		private readonly DropOutStack<ICameraBehaviour> cameraBehaviourHistory = new();
		
		public CameraSystem(ILogger logger)
		{
			this.logger = logger;
		}
		
		/// <inheritdoc />
		public void Dispose() { }
		
		/// <inheritdoc />
		public void Update(TimeSpan deltaTime)
		{
			if (cameraProvider == null)
			{
				return;
			}

			if (inBehaviourTransition)
			{
				TransitionUpdate(deltaTime);
				return;
			}
			
			if (activeBehaviour != null)
			{
				BehaviourUpdate(deltaTime);
			}
		}

		private void BehaviourUpdate(TimeSpan deltaTime)
		{
			activeBehaviour.DoUpdate(deltaTime);
			
			Transform cameraTransform = Camera.transform;
			cameraTransform.position = activeBehaviour.CameraState.Position;
			cameraTransform.rotation = activeBehaviour.CameraState.Rotation;
		}

		private void TransitionUpdate(TimeSpan deltaTime)
		{
			// TODO: implement transitions
		}

		/// <inheritdoc />
		public void SetCameraProvider(ICameraProvider cameraProvider)
		{
			this.cameraProvider = cameraProvider;
		}

		/// <inheritdoc />
		public void SwitchTo(ICameraBehaviour targetBehaviour)
		{
			cameraBehaviourHistory.Push(activeBehaviour);
			
			activeBehaviour?.OnDisposal.Unregister(OnBehaviourDisposed);
			activeBehaviour?.Disable();
			
			activeBehaviour = targetBehaviour;
			
			activeBehaviour.Enable();
			activeBehaviour.OnDisposal.Register(OnBehaviourDisposed);
			
			Camera.fieldOfView = activeBehaviour.CameraState.FieldOfView;
		}

		/// <inheritdoc />
		public void TransitionTo(ICameraBehaviour targetBehaviour)
		{
			// TODO: implement transitions
		}
		
		private void OnBehaviourDisposed()
		{
			while (true)
			{
				if (cameraBehaviourHistory.TryPop(out ICameraBehaviour cameraBehaviour))
				{
					if (cameraBehaviour == null)
					{
						continue;
					}
					
					SwitchTo(cameraBehaviour);
					return;
				}

				logger.Error.Log($"CameraSystem: No valid behaviour found after disposal.");
				return;
			}
		}
	}
}
