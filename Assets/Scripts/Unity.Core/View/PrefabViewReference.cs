using Unity.Core.AssetLoading;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Unity.Core.View
{
	/// <summary>
	/// A reference to a <see cref="TViewInterface"/> <see cref="Component"/> on an <see cref="Addressables"/> prefab.
	/// </summary>
	/// <remarks>
	/// Don't forget to add <see cref="System.SerializableAttribute"/> to an inherited class.
	/// </remarks>
	/// <typeparam name="TViewInterface">The type of the referenced view.</typeparam>

	// TODO: Make this implementation not relying on handle tracking anymore. It's too expensive.
	public abstract class PrefabViewReference<TViewInterface> : ComponentReference<TViewInterface>
		where TViewInterface : IView
	{
		/// <inheritdoc />
		protected PrefabViewReference(string guid) : base(guid) { }
	}
}
