using System;
using System.Collections.Generic;
using Core.Factory;

namespace Core.Dependency
{
	/// <summary>
	/// Capable of resolving dependencies and injecting these into existing objects.<br/>
	/// <br/>
	/// To inject the bound resolve types into new instance use <see cref="IFactory.Create{T}()"/>.<br/>
	/// To inject the bound resolve types into existing objects use <see cref="IDependencyResolver.Inject"/>.
	/// </summary>
	public interface IDependencyResolver
	{
		/// <inheritdoc cref="TryResolve{T}"/>.
		/// <exception cref="InvalidOperationException">If no instance is bound to <see cref="T"/>.</exception>
		T Resolve<T>() where T : class;

		/// <summary>
		/// Access the instance bound to <see cref="T"/>.
		/// </summary>
		bool TryResolve<T>(out T instance) where T : class;

		/// <summary>
		/// Injects bound and given instances into all functions of the given <see cref="object"/> that have a <see cref="ConstructAttribute"/>.<br/>
		/// </summary>
		/// <remarks>
		/// Multiple functions with <see cref="ConstructAttribute"/> are called in inheritance order (base classes first).<br/>
		/// If there are multiple functions with <see cref="ConstructAttribute"/> in a class definition, call order is not well-defined.<br/>
		/// </remarks>
		/// <exception cref="ArgumentNullException">If any parameter is null.</exception>
		void Inject(object target);

		/// <inheritdoc cref="Inject"/>
		void Inject<TArg0>(object target, TArg0 arg0)
			where TArg0 : class;

		/// <inheritdoc cref="Inject"/>
		void Inject<TArg0, TArg1>(object target, TArg0 arg0, TArg1 arg1)
			where TArg0 : class
			where TArg1 : class;

		/// <inheritdoc cref="Inject"/>
		void Inject<TArg0, TArg1, TArg2>(object target, TArg0 arg0, TArg1 arg1, TArg2 arg2)
			where TArg0 : class
			where TArg1 : class
			where TArg2 : class;

		/// <inheritdoc cref="Inject"/>
		void InjectAll<T>(IEnumerable<T> targets) where T : class;

		/// <summary>
		/// Creates a new <see cref="DependencyContainer"/> with this instance as its parent.
		/// </summary>
		/// <remarks>
		/// A child container has access to any binding of the parent container.<br/>
		/// A parent container has <b>NO</b> access to any binding of a child container.<br/>
		/// The caller of this function is responsible for taking care of the returned <see cref="IDisposable"/>.
		/// </remarks>
		DependencyContainer CreateChildContainer();
	}
}
