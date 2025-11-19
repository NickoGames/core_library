using System;

namespace Unity.Core.View
{
	/// <summary>
	/// An <see cref="IView"/> that can receive continuous calls.
	/// </summary>
	public interface IUpdateableView
	{
		/// <summary>
		/// Called each frame.
		/// </summary>
		void DoUpdate(TimeSpan deltaTime);
	}
}
