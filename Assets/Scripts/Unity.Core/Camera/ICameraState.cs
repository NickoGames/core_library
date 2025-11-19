using UnityEngine;

namespace Unity.Core.Camera
{
	public interface ICameraState
	{
		/// <summary>
		/// Current position of the camera.
		/// </summary>
		Vector3 Position { get; }
		
		/// <summary>
		/// Current rotation of the Camera.
		/// </summary>
		Quaternion Rotation { get; }
		
		/// <summary>
		/// Current field of view of the Camera.
		/// </summary>
		float FieldOfView { get; }
	}
}
