using System;

namespace Unity.Core.Singleton
{
	public class UniqueMonoBehaviourException : Exception
	{
		/// <summary>
		/// Thrown when more than one instance of singleton is created.
		/// </summary>
		public UniqueMonoBehaviourException(string message) : base(message) { }
	}
}
