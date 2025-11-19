using Core.Events;

namespace Core.Dirty
{
	/// <summary>
	/// An object that can become dirty (having unsaved changes).
	/// </summary>
	/// <typeparam name="TObject"></typeparam>
	public interface IDirtyable<out TObject>
	{
		/// <summary>
		/// Will be called when the object became dirty.
		/// </summary>
		IEvent<TObject> OnDirty { get; }
		
		/// <summary>
		/// <see cref="true"/> if the object is dirty.
		/// </summary>
		bool IsDirty { get; }

		/// <summary>
		/// Sets the object to be not dirty anymore.
		/// </summary>
		void UnsetDirty();
	}
}
