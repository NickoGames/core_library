using System;
using Core.Events;

namespace Unity.Core.Camera.Behaviour
{
	/// <summary>
	/// Used by <see cref="CameraSystem"/> to control the camera.
	/// </summary>
	public interface ICameraBehaviour
	{
		IEvent OnDisposal { get; }
		
		/// <summary>
		/// Current state of the simulated camera values.
		/// </summary>
		ICameraState CameraState { get; }
		
		/// <summary>
		/// Enables the <see cref="ICameraBehaviour"/>.<br />
		/// Happens after every switch or transition of the active camera behaviour.
		/// </summary>
		void Enable();
		
		/// <summary>
		/// Disables the <see cref="ICameraBehaviour"/>.<br />
		/// Happens before every switch or transition of the active camera behaviour.
		/// </summary>
		void Disable();

		/// <summary>
		/// Updates the <see cref="ICameraBehaviour"/>.
		/// </summary>
		/// <param name="deltaTime"><see cref="TimeSpan"/> since last update.</param>
		void DoUpdate(TimeSpan deltaTime);
		
		void ValidateConfiguration();
	}
}
