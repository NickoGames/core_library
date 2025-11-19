namespace Unity.Core.View
{
	/// <summary>
	/// An <see cref="IView"/> that can receive an initial call, when initialization is finished.
	/// </summary>
	public interface IRunnableView
	{
		/// <summary>
		/// Called when initialization is finished.
		/// </summary>
		void Run();
	}
}
