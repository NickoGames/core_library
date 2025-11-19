using System;

namespace Core.Dependency
{
	/// <inheritdoc cref="Binding"/>
	public readonly struct Binding<TResolve> where TResolve : class
	{
		/// <inheritdoc cref="Binding.container"/>
		private readonly DependencyContainer container;

		private static readonly Type[] _resolveTypes = {typeof(TResolve)};

		public Binding(DependencyContainer container)
		{
			this.container = container;
		}

		/// <inheritdoc cref="Binding.To{TInstance}(TInstance)"/>
		public void To<TInstance>(TInstance instance) where TInstance : class, TResolve
		{
			container.ThrowIfDisposed();

			container.BindInstance_Internal<TResolve>(instance);
		}

		/// <inheritdoc cref="Binding.To{TInstance}()"/>
		public void To<TInstance>() where TInstance : class, TResolve
		{
			Binding.To<TInstance>(container, _resolveTypes);
		}

		/// <inheritdoc cref="Binding.To{TInstance}()"/>
		public void To<TInstance>(Func<TInstance> createFunc) where TInstance : class, TResolve
		{
			Binding.To(container, createFunc, _resolveTypes);
		}
	}

	/// <inheritdoc cref="Binding"/>
	public readonly struct Binding<TResolve1, TResolve2> where TResolve1 : class where TResolve2 : class
	{
		/// <inheritdoc cref="Binding.container"/>
		private readonly DependencyContainer container;

		private static readonly Type[] _resolveTypes = {typeof(TResolve1), typeof(TResolve2)};

		public Binding(DependencyContainer container)
		{
			this.container = container;
		}

		/// <inheritdoc cref="Binding.To{TInstance}(TInstance)"/>
		public void To<TInstance>(TInstance instance)
			where TInstance : class, TResolve1, TResolve2
		{
			container.ThrowIfDisposed();

			container.BindInstance_Internal<TResolve1>(instance);
			container.BindInstance_Internal<TResolve2>(instance);
		}

		/// <inheritdoc cref="Binding.To{TInstance}()"/>
		public void To<TInstance>() where TInstance : class, TResolve1, TResolve2
		{
			Binding.To<TInstance>(container, _resolveTypes);
		}

		/// <inheritdoc cref="Binding.To{TInstance}()"/>
		public void To<TInstance>(Func<TInstance> createFunc) where TInstance : class, TResolve1, TResolve2
		{
			Binding.To(container, createFunc, _resolveTypes);
		}
	}

	/// <inheritdoc cref="Binding"/>
	public readonly struct Binding<TResolve1, TResolve2, TResolve3>
		where TResolve1 : class where TResolve2 : class where TResolve3 : class
	{
		/// <inheritdoc cref="Binding.container"/>
		private readonly DependencyContainer container;

		private static readonly Type[] _resolveTypes = {typeof(TResolve1), typeof(TResolve2), typeof(TResolve3)};

		public Binding(DependencyContainer container)
		{
			this.container = container;
		}

		/// <inheritdoc cref="Binding.To{TInstance}(TInstance)"/>
		public void To<TInstance>(TInstance instance)
			where TInstance : class, TResolve1, TResolve2, TResolve3
		{
			container.ThrowIfDisposed();

			container.BindInstance_Internal<TResolve1>(instance);
			container.BindInstance_Internal<TResolve2>(instance);
			container.BindInstance_Internal<TResolve3>(instance);
		}

		/// <inheritdoc cref="Binding.To{TInstance}()"/>
		public void To<TInstance>() where TInstance : class, TResolve1, TResolve2, TResolve3
		{
			Binding.To<TInstance>(container, _resolveTypes);
		}

		/// <inheritdoc cref="Binding.To{TInstance}()"/>
		public void To<TInstance>(Func<TInstance> createFunc) where TInstance : class, TResolve1, TResolve2, TResolve3
		{
			Binding.To(container, createFunc, _resolveTypes);
		}
	}

	/// <summary>
	/// Transient object to finish a started binding.
	/// </summary>
	/// <remarks>
	/// Bindings can be started via <see cref="DependencyContainer.Bind{TResolve}"/>.
	/// </remarks>
	public readonly struct Binding
	{
		private readonly Type resolveType;

		/// <summary>
		/// The <seealso cref="DependencyContainer"/> this instance belongs to.
		/// </summary>
		private readonly DependencyContainer container;

		public Binding(Type resolveType, DependencyContainer container)
		{
			this.resolveType = resolveType;
			this.container = container;
		}

		/// <summary>
		/// The given <see cref="instance"/> will be available via <see cref="IDependencyContainer.Resolve{T}"/> and will be injected via <see cref="IDependencyContainer.Inject"/>.
		/// </summary>
		public void To<TInstance>(TInstance instance) where TInstance : class
		{
			container.ThrowIfDisposed();

			container.BindInstanceToResolveType_Internal(resolveType, instance);
		}

		/// <summary>
		/// If an instance of the resolve type is requested by <see cref="IDependencyContainer.Resolve{T}"/> or required by <see cref="IDependencyContainer.Inject"/>,<br/>
		/// an instance of <see cref="TInstance"/> will be created and bound to the resolve type.
		/// </summary>
		/// <remarks>
		/// If multiple viable constructors exist for <see cref="TInstance"/>, the first one found is used.
		/// </remarks>
		public void To<TInstance>() where TInstance : class
		{
			To<TInstance>(container, resolveType);
		}

		internal static void To<TInstance>(DependencyContainer container, params Type[] resolveTypes)
			where TInstance : class
		{
			container.ThrowIfDisposed();

			foreach (Type resolveType in resolveTypes)
			{
				if (container.boundInstancesByResolveType.ContainsKey(resolveType)
				    || container.lazyBindingInstanceTypeByResolveType.ContainsKey(resolveType))
				{
					throw new ArgumentException($"{nameof(Type)} {resolveType} already bound.");
				}
			}

			foreach (Type resolveType in resolveTypes)
			{
				container.lazyBindingInstanceTypeByResolveType.Add(resolveType, typeof(TInstance));
			}
			container.lazyResolveTypesByBindingInstanceType.Add(typeof(TInstance), resolveTypes);
		}

		internal static void To<TInstance>(
			DependencyContainer container,
			Func<TInstance> createFunc,
			params Type[] resolveTypes)
			where TInstance : class
		{
			container.ThrowIfDisposed();

			To<TInstance>(container, resolveTypes);

			container.createFunctionsByInstanceType.Add(typeof(TInstance), createFunc);
		}
	}
}
