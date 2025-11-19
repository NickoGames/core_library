using System;
using System.Collections.Generic;
using Core.Events;

namespace Core.Dirty
{
	/// <summary>
	/// Base class implementing the <see cref="IDirtyable{TDirtyObject}"/> interface.<br/>
	/// This class takes care of the implementation of the <see cref="IDirtyable{TDirtyObject}"/> interface as well as the handling of children that also do implement it.
	/// </summary>
	/// <remarks>
	/// You can simply add/remove children using the <see cref="AddDirtyChild{TChildModel}"/> and <see cref="RemoveDirtyChild{TChildModel}"/> methods.<br/>
	/// You can set yourself dirty using the <see cref="IsDirty"/> property which automatically calls the <see cref="OnDirty"/> method and will be forwarded to the parent(s).
	/// </remarks>
	public abstract class DirtyableObject<TObject> : IDirtyable<TObject>, IDisposable
		where TObject : DirtyableObject<TObject>
	{
		/// <inheritdoc />
		public IEvent<TObject> OnDirty => onDirty;
		private readonly MultiRegisterEvent<TObject> onDirty = new ();

		/// <inheritdoc />
		/// <remarks>
		/// If implemented properly, this will be forwarded to all parents.<br/>
		/// If the object is already dirty, the <see cref="OnDirty"/> event wont be called again.
		/// </remarks>
		public bool IsDirty
		{
			get
			{
				if (isDirty)
				{
					return true;
				}

				foreach (IChildWrapper child in childWrapperByChildren.Values)
				{
					if (child.IsDirty)
					{
						return true;
					}
				}

				return false;
			}
			protected set
			{
				if (value == isDirty)
				{
					return;
				}

				isDirty = value;

				if (isDirty)
				{
					onDirty.Invoke((TObject)this);
					OnBecameDirty();
				}
			}
		}
		private bool isDirty;

		private Dictionary<object, IChildWrapper> childWrapperByChildren = new();

		/// <inheritdoc />
		public void Dispose()
		{
			OnDispose();

			foreach (IChildWrapper childWrapper in childWrapperByChildren.Values)
			{
				childWrapper.OnDirty.Unregister(ChildBecameDirty);
				childWrapper.Dispose();
			}
		}

		/// <summary>
		/// Will be called when the object is disposed.
		/// </summary>
		protected virtual void OnDispose() { }

		/// <inheritdoc />
		/// <remarks>
		/// This will call the <see cref="UnsetDirty"/> of all children as well.
		/// </remarks>
		public void UnsetDirty()
		{
			isDirty = false;

			foreach (IChildWrapper child in childWrapperByChildren.Values)
			{
				child.UnsetDirty();
			}
		}

		/// <summary>
		/// Adds a child to be observed. If the child becomes dirty, this object will become dirty as well.
		/// </summary>
		protected void AddDirtyChild<TChildObject>(IDirtyable<TChildObject> child)
		{
			var childWrapper = new ChildWrapper<TChildObject>(child);
			childWrapper.OnDirty.Register(ChildBecameDirty);

			childWrapperByChildren.Add(child, childWrapper);
		}

		/// <summary>
		/// Removes the observed child.
		/// </summary>
		protected void RemoveDirtyChild<TChildObject>(IDirtyable<TChildObject> child)
		{
			childWrapperByChildren[child].OnDirty.Unregister(ChildBecameDirty);
			childWrapperByChildren.Remove(child);
		}

		/// <summary>
		/// Will be called right after the model became dirty.
		/// </summary>
		protected virtual void OnBecameDirty() { }

		private void ChildBecameDirty()
		{
			IsDirty = true;
		}

		private interface IChildWrapper : IDisposable
		{
			IEvent OnDirty { get; }
			bool IsDirty { get; }

			void UnsetDirty();
		}

		private class ChildWrapper<TObject> : IChildWrapper
		{
			public IEvent OnDirty => onDirty;
			private readonly MultiRegisterEvent onDirty = new();

			public bool IsDirty => child.IsDirty;

			private readonly IDirtyable<TObject> child;

			public ChildWrapper(IDirtyable<TObject> child)
			{
				this.child = child;
				child.OnDirty.Register(CallOnDirty);
			}

			/// <inheritdoc />
			public void Dispose()
			{
				child.OnDirty.Unregister(CallOnDirty);
			}

			/// <inheritdoc />
			public void UnsetDirty()
			{
				child.UnsetDirty();
			}

			private void CallOnDirty(TObject child)
			{
				onDirty.Invoke();
			}
		}
	}
}
