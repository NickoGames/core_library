namespace Unity.Core.View
{
	/// <summary>
	/// Provides functionality to release a <see cref="ViewHandle"/>.
	/// </summary>
	/// <remarks>
	/// E.g. <see cref="ViewHandle"/>s are provided by a <see cref="IGameObjectViewProvider"/> or a <see cref="ISceneViewLoader"/>.
	/// </remarks>
	public interface IViewReleaser
	{
		/// <summary>
		/// Releases the provided <see cref="ViewHandle"/>.<br/>
		/// If a <see cref="IView"/> instance has already been constructed, the instance will be disposed beforehand.
		/// </summary>
		void ReleaseView(ViewHandle viewHandle);
	}
}
