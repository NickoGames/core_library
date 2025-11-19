using UnityEngine;

namespace Unity.Core.Singleton
{
	/// <summary>
	/// Ensures that derived <see cref="MonoBehaviour"/>s have only a single instance.<br/>
	/// A <see cref="UniqueMonoBehaviourException"/> will be thrown if a second instance is created.
	/// </summary>
	/// <typeparam name="T">The derived <see cref="MonoBehaviour"/>.</typeparam>
	public abstract class UniqueMonoBehaviour<T> : MonoBehaviour where T : UniqueMonoBehaviour<T>
	{
		private static T _instance;

		protected virtual void Awake()
		{
			if (_instance != null)
			{
				throw new UniqueMonoBehaviourException($"More than one instance of {typeof(T).Name} found.");
			}

			_instance = (T) this;
		}
	}
}
