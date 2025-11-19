using Core.Dependency;
using UnityEngine;

namespace Unity.Core.View
{
	/// <summary>
	/// Base class for views on game objects or prefabs respectively.
	/// </summary>
	public abstract class GameObjectView : ViewNode, IRunnableView
	{
		/// <summary>
		/// Root transform of this view.
		/// </summary>
		public Transform Transform { get; private set; }

		[Construct]
		private void Construct()
		{
			Transform = transform;
		}
	}
}
