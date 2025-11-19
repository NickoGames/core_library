using Unity.Core.Camera.Behaviour;

namespace Unity.Core.Camera
{
	/// <summary>
	/// Enables requests to change currently active <see cref="ICameraBehaviour"/>.
	/// </summary>
	public interface ICameraSystem
	{
		/// <summary>
		/// Returns the currently used <see cref="UnityEngine.Camera"/>.
		/// </summary>
		UnityEngine.Camera Camera { get; }

		/// <summary>
		/// Sets the currently used <see cref="ICameraProvider"/>.
		/// </summary>
		/// <param name="cameraProvider"><see cref="ICameraProvider"/> to use</param>
		void SetCameraProvider(ICameraProvider cameraProvider);
		
		/// <summary>
		/// Switches the active <see cref="ICameraBehaviour"/> directly to the <paramref name="targetBehaviour"/>.
		/// </summary>
		/// <param name="targetBehaviour"><see cref="ICameraBehaviour"/> to switch to.</param>
		void SwitchTo(ICameraBehaviour targetBehaviour);

		/// <summary>
		/// Starts a transition to the <paramref name="targetBehaviour"/>.
		/// </summary>
		/// <param name="targetBehaviour"><see cref="ICameraBehaviour"/> to transition to.</param>
		void TransitionTo(ICameraBehaviour targetBehaviour);
	}
}
