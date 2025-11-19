using System;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;

namespace Unity.Core.View
{
	/// <summary>
	/// A reference to a scene view in an <see cref="Addressables"/> <see cref="Scene"/>.
	/// </summary>
	public interface ISceneViewReference
	{
		/// <summary>
		/// The <see cref="Guid"/> of the 
		/// </summary>
		string SceneGuid { get; }

		/// <summary>
		/// Indicates if the reference has been set up with a valid Guid.
		/// </summary>
		bool IsSceneGuidValid { get; }
	}
}
