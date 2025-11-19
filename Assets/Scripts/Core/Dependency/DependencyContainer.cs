using System;
using System.Collections.Generic;
using System.Diagnostics;
using Core.Factory;

namespace Core.Dependency
{
	/// <inheritdoc cref="IDependencyContainer"/>
	public sealed class DependencyContainer : IDependencyContainer, IDisposable
	{
		internal readonly Dictionary<Type, object> boundInstancesByResolveType = new();

		internal readonly HashSet<IDisposable> disposableInstances = new();

		internal readonly Dictionary<Type, Type> lazyBindingInstanceTypeByResolveType = new();
		internal readonly Dictionary<Type, Type[]> lazyResolveTypesByBindingInstanceType = new();
		internal readonly Dictionary<Type, Func<object>> createFunctionsByInstanceType = new();

		private readonly DependencyContainer parent;

		private readonly HashSet<DependencyContainer> children = new();

		internal bool disposed;

		public DependencyContainer() { }

		private DependencyContainer(DependencyContainer parent) : this()
		{
			this.parent = parent;
		}

		/// <inheritdoc />
		public void Dispose()
		{
			if (disposed)
			{
				return;
			}

			// prevent additional calls
			disposed = true;

			while (children.Count > 0)
			{
				using HashSet<DependencyContainer>.Enumerator enumerator = children.GetEnumerator();
				enumerator.MoveNext();

				// ReSharper disable once PossibleNullReferenceException - Reason count was checked above.
				enumerator.Current.Dispose();
			}
			Debug.Assert(children.Count == 0);

			foreach (IDisposable disposableInstance in disposableInstances)
			{
				disposableInstance.Dispose();
			}

			boundInstancesByResolveType.Clear();
			disposableInstances.Clear();
			lazyBindingInstanceTypeByResolveType.Clear();
			lazyResolveTypesByBindingInstanceType.Clear();

			parent?.children.Remove(this);
		}

		/// <inheritdoc />
		public Binding<TResolve> Bind<TResolve>() where TResolve : class
		{
			if (disposed)
			{
				throw new ObjectDisposedException(nameof(DependencyContainer));
			}

			ThrowIfReservedType<TResolve>();

			return new Binding<TResolve>(this);
		}

		/// <inheritdoc />
		public Binding<TResolve1, TResolve2> Bind<TResolve1, TResolve2>()
			where TResolve1 : class where TResolve2 : class
		{
			if (disposed)
			{
				throw new ObjectDisposedException(nameof(DependencyContainer));
			}

			ThrowIfReservedType<TResolve1>();
			ThrowIfReservedType<TResolve2>();

			return new Binding<TResolve1, TResolve2>(this);
		}

		/// <inheritdoc />
		public Binding<TResolve1, TResolve2, TResolve3> Bind<TResolve1, TResolve2, TResolve3>()
			where TResolve1 : class where TResolve2 : class where TResolve3 : class
		{
			if (disposed)
			{
				throw new ObjectDisposedException(nameof(DependencyContainer));
			}

			ThrowIfReservedType<TResolve1>();
			ThrowIfReservedType<TResolve2>();
			ThrowIfReservedType<TResolve3>();

			return new Binding<TResolve1, TResolve2, TResolve3>(this);
		}

		/// <inheritdoc />
		public Binding Bind(Type resolveType)
		{
			if (disposed)
			{
				throw new ObjectDisposedException(nameof(DependencyContainer));
			}

			ThrowIfReservedType(resolveType);

			return new Binding(resolveType, this);
		}

		internal void BindInstance_Internal<TResolve>(TResolve instance) where TResolve : class
		{
			BindInstanceToResolveType_Internal(typeof(TResolve), instance);
		}

		internal void BindInstanceToResolveType_Internal(Type resolveType, object instance)
		{
			boundInstancesByResolveType.Add(resolveType, instance);
		}

		/// <inheritdoc />
		public T Resolve<T>() where T : class
		{
			if (disposed)
			{
				throw new ObjectDisposedException(nameof(DependencyContainer));
			}

			if (!TryResolve(out T instance))
			{
				throw new InvalidOperationException($"No instance bound to {typeof(T)}.");
			}

			return instance;
		}

		/// <inheritdoc />
		public bool TryResolve<T>(out T instance) where T : class
		{
			if (disposed)
			{
				throw new ObjectDisposedException(nameof(DependencyContainer));
			}

			if (typeof(T) == typeof(IDependencyResolver))
			{
				instance = (T)(object)this;
				return true;
			}
			
			if (typeof(T) == typeof(IFactory))
			{
				instance = (T)(object)this;
				return true;
			}

			// Is an instance directly available?
			if (boundInstancesByResolveType.TryGetValue(typeof(T), out object untypedInstance))
			{
				instance = (T)untypedInstance;
				return true;
			}

			// Can an instance be constructed?
			if (TryResolveLazy(out instance))
			{
				return true;
			}

			// can any parent container provide an instance?
			if (parent != null && parent.TryResolve(out instance))
			{
				return true;
			}

			instance = default;
			return false;
		}

		/// <inheritdoc />
		public T Create<T>()
		{
			if (disposed)
			{
				throw new ObjectDisposedException(nameof(DependencyContainer));
			}

			return DependencyInjection.ConstructInstance<T>(this);
		}

		/// <inheritdoc />
		public object Create(Type instanceType)
		{
			ThrowIfDisposed();

			return DependencyInjection.ConstructInstance(instanceType, this);
		}

		/// <inheritdoc />
		public object Create<TArg0>(Type instanceType, TArg0 arg0)
			where TArg0 : class
		{
			ThrowIfDisposed();
			ThrowIfNull(arg0, nameof(arg0));

			using DependencyContainer childContainer = CreateChildContainer();

			childContainer.Bind<TArg0>().To(arg0);

			return childContainer.Create(instanceType);
		}

		/// <inheritdoc />
		public object Create<TArg0, TArg1>(Type instanceType, TArg0 arg0, TArg1 arg1)
			where TArg0 : class
			where TArg1 : class
		{
			ThrowIfDisposed();
			ThrowIfNull(arg0, nameof(arg0));
			ThrowIfNull(arg1, nameof(arg1));

			using DependencyContainer childContainer = CreateChildContainer();

			childContainer.Bind<TArg0>().To(arg0);
			childContainer.Bind<TArg1>().To(arg1);

			return childContainer.Create(instanceType);
		}

		/// <inheritdoc />
		public object Create<TArg0, TArg1, TArg2>(Type instanceType, TArg0 arg0, TArg1 arg1, TArg2 arg2)
			where TArg0 : class
			where TArg1 : class
			where TArg2 : class
		{
			ThrowIfDisposed();
			ThrowIfNull(arg0, nameof(arg0));
			ThrowIfNull(arg1, nameof(arg1));
			ThrowIfNull(arg2, nameof(arg2));

			using DependencyContainer childContainer = CreateChildContainer();

			childContainer.Bind<TArg0>().To(arg0);
			childContainer.Bind<TArg1>().To(arg1);
			childContainer.Bind<TArg2>().To(arg2);

			return childContainer.Create(instanceType);
		}

		/// <inheritdoc />
		public T Create<T, TArg0>(TArg0 arg0)
			where TArg0 : class
		{
			ThrowIfDisposed();
			ThrowIfNull(arg0, nameof(arg0));
			ThrowIfNull(arg0, nameof(arg0));
			using DependencyContainer childContainer = CreateChildContainer();

			childContainer.Bind<TArg0>().To(arg0);

			return childContainer.Create<T>();
		}

		/// <inheritdoc />
		public T Create<T, TArg0, TArg1>(TArg0 arg0, TArg1 arg1)
			where TArg0 : class
			where TArg1 : class
		{
			ThrowIfDisposed();
			ThrowIfNull(arg0, nameof(arg0));
			ThrowIfNull(arg1, nameof(arg1));

			using DependencyContainer childContainer = CreateChildContainer();

			childContainer.Bind<TArg0>().To(arg0);
			childContainer.Bind<TArg1>().To(arg1);

			return childContainer.Create<T>();
		}

		/// <inheritdoc />
		public T Create<T, TArg0, TArg1, TArg2>(TArg0 arg0, TArg1 arg1, TArg2 arg2)
			where TArg0 : class
			where TArg1 : class
			where TArg2 : class
		{
			ThrowIfDisposed();
			ThrowIfNull(arg0, nameof(arg0));
			ThrowIfNull(arg1, nameof(arg1));
			ThrowIfNull(arg2, nameof(arg2));

			using DependencyContainer childContainer = CreateChildContainer();

			childContainer.Bind<TArg0>().To(arg0);
			childContainer.Bind<TArg1>().To(arg1);
			childContainer.Bind<TArg2>().To(arg2);

			return childContainer.Create<T>();
		}

		/// <inheritdoc />
		public void Inject(object target)
		{
			ThrowIfDisposed();
			ThrowIfNull(target, nameof(target));

			DependencyInjection.InjectDependencies(target, this);
		}

		/// <inheritdoc />
		public void Inject<TArg0>(object target, TArg0 arg0) where TArg0 : class
		{
			ThrowIfDisposed();
			ThrowIfNull(target, nameof(target));
			ThrowIfNull(arg0, nameof(arg0));

			using DependencyContainer childContainer = CreateChildContainer();

			childContainer.Bind<TArg0>().To(arg0);

			childContainer.Inject(target);
		}

		/// <inheritdoc />
		public void Inject<TArg0, TArg1>(object target, TArg0 arg0, TArg1 arg1)
			where TArg0 : class where TArg1 : class
		{
			ThrowIfDisposed();
			ThrowIfNull(target, nameof(target));
			ThrowIfNull(arg0, nameof(arg0));
			ThrowIfNull(arg1, nameof(arg1));

			using DependencyContainer childContainer = CreateChildContainer();

			childContainer.Bind<TArg0>().To(arg0);
			childContainer.Bind<TArg1>().To(arg1);

			childContainer.Inject(target);
		}

		/// <inheritdoc />
		public void Inject<TArg0, TArg1, TArg2>(object target, TArg0 arg0, TArg1 arg1, TArg2 arg2)
			where TArg0 : class where TArg1 : class where TArg2 : class
		{
			ThrowIfDisposed();
			ThrowIfNull(target, nameof(target));
			ThrowIfNull(arg0, nameof(arg0));
			ThrowIfNull(arg1, nameof(arg1));
			ThrowIfNull(arg2, nameof(arg2));

			using DependencyContainer childContainer = CreateChildContainer();

			childContainer.Bind<TArg0>().To(arg0);
			childContainer.Bind<TArg1>().To(arg1);
			childContainer.Bind<TArg2>().To(arg2);

			childContainer.Inject(target);
		}

		/// <inheritdoc />
		public void InjectAll<T>(IEnumerable<T> targets) where T : class
		{
			if (disposed)
			{
				throw new ObjectDisposedException(nameof(DependencyContainer));
			}

			AggregateException exception = null;

			foreach (T target in targets)
			{
				try
				{
					Inject(target);
				}
				catch (Exception e)
				{
					exception = new AggregateException(exception ?? e);
				}
			}

			if (exception != null)
			{
				throw exception.Flatten();
			}
		}

		/// <inheritdoc />
		public DependencyContainer CreateChildContainer()
		{
			var childContainer = new DependencyContainer(this);

			children.Add(childContainer);

			return childContainer;
		}

		/// <summary>
		/// Creates an instance of <see cref="TResolve"/> if their type was previously bound as lazy.
		/// </summary>
		/// <returns>Indicates if the instance could be created.</returns>
		private bool TryResolveLazy<TResolve>(out TResolve instance) where TResolve : class
		{
			if (!lazyBindingInstanceTypeByResolveType.TryGetValue(typeof(TResolve), out Type instanceType))
			{
				instance = default;
				return false;
			}

			Type[] resolveTypes = lazyResolveTypesByBindingInstanceType[instanceType];
			lazyResolveTypesByBindingInstanceType.Remove(instanceType);

			foreach (Type resolveType in resolveTypes)
			{
				lazyBindingInstanceTypeByResolveType.Remove(resolveType);
			}

			if (createFunctionsByInstanceType.TryGetValue(instanceType, out Func<object> createFunc))
			{
				createFunctionsByInstanceType.Remove(instanceType);

				instance = (TResolve) createFunc();
			}
			else
			{
				instance = (TResolve) DependencyInjection.ConstructInstance(instanceType, this);
			}

			foreach (Type resolveType in resolveTypes)
			{
				Bind(resolveType).To(instance);
			}

			// ReSharper disable once HeapView.PossibleBoxingAllocation - Reason: TResolve is a reference type
			if (instance is IDisposable disposableInstance)
			{
				disposableInstances.Add(disposableInstance);
			}

			return true;
		}

		internal void ThrowIfDisposed()
		{
			if (disposed)
			{
				throw new ObjectDisposedException(nameof(DependencyContainer));
			}
		}

		private void ThrowIfNull(object parameter, string parameterName)
		{
			if (parameter == null)
			{
				throw new ArgumentNullException(parameterName);
			}
		}

		private void ThrowIfReservedType<TResolve>()
		{
			ThrowIfReservedType(typeof(TResolve));
		}

		private void ThrowIfReservedType(Type resolveType)
		{
			if (resolveType == typeof(IDependencyResolver))
			{
				throw new ArgumentException(
					$"Not allowed to bind {nameof(IDependencyResolver)}. Reserved for this {GetType().Name} instance itself.");
			}

			if (resolveType == typeof(IFactory))
			{
				throw new ArgumentException(
					$"Not allowed to bind {nameof(IFactory)}. Reserved for this {GetType().Name} instance itself.");
			}
		}
	}
}
