using System;
using Core.Factory;

namespace Core.Dependency
{
	/// <summary>
	/// Holds different resolve types and is capable of injecting these into new or existing objects.<br/>
	/// <br/>
	/// To bind resolve types to this container use <see cref="Bind{TResolve}"/>.<br/>
	/// To inject the bound resolve types into new instance use <see cref="IFactory.Create{T}()"/>.<br/>
	/// To inject the bound resolve types into existing objects use <see cref="IDependencyResolver.Inject"/>.
	/// </summary>
	public interface IDependencyContainer : IDependencyResolver, IFactory
	{
		/// <summary>
		/// Initiates binding for <see cref="TResolve"/>.
		/// </summary>
		/// <remarks>
		/// Binding must be completing by a call to an overload of <see cref="Binding{T}.To{T}()"/> on the returned instance.<br/>
		/// <see cref="IDependencyResolver"/> is a reserved resolve type, which will always be resolved into this instance itself.
		/// </remarks>
		/// <exception cref="ArgumentException">Thrown if <see cref="TResolve"/> is <see cref="IDependencyResolver"/>.</exception>
		Binding<TResolve> Bind<TResolve>()
			where TResolve : class;

		/// <inheritdoc cref="Bind{TResolve}"/>
		Binding<TResolve1, TResolve2> Bind<TResolve1, TResolve2>()
			where TResolve1 : class where TResolve2 : class;

		/// <inheritdoc cref="Bind{TResolve}"/>
		Binding<TResolve1, TResolve2, TResolve3> Bind<TResolve1, TResolve2, TResolve3>()
			where TResolve1 : class where TResolve2 : class where TResolve3 : class;

		/// <inheritdoc cref="Bind{TResolve}"/>
		Binding Bind(Type resolveType);
	}
}
