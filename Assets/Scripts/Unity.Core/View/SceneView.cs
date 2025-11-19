using UnityEngine;

namespace Unity.Core.View
{
	/// <summary>
	/// Base class for views on scenes.<br/>
	/// A <see cref="SceneView"/> must be attached to a root <see cref="GameObject"/> in the scene.<br/>
	/// There must not be more than one <see cref="SceneView"/> in a scene.
	/// </summary>
	public abstract class SceneView : ViewNode, IRunnableView
	{
	}	
}
