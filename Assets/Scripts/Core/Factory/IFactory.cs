using System;

namespace Core.Factory
{
	/// <summary>
	/// Capable of creating new instances while injecting given dependencies.
	/// </summary>
    public interface IFactory
    {
	    /// <summary>
	    /// Creates a new instance by injecting given instances into a viable constructor of <see cref="T"/>.<br/>
	    /// </summary>
	    /// <remarks>
	    /// If multiple viable constructors exist for <see cref="T"/>, it's not defined which is used.
	    /// </remarks>
	    T Create<T>();

	    /// <inheritdoc cref="Create{T}()"/>
	    object Create(Type instanceType);

		/// <inheritdoc cref="Create{T}()"/>
		/// <exception cref="ArgumentNullException">Thrown if any parameter is null.</exception>
		object Create<TArg0>(Type instanceType, TArg0 arg0)
		    where TArg0 : class;

		/// <inheritdoc cref="Create{T}()"/>
		object Create<TArg0, TArg1>(Type instanceType, TArg0 arg0, TArg1 arg1)
		    where TArg0 : class
		    where TArg1 : class;

		/// <inheritdoc cref="Create{T}()"/>
		object Create<TArg0, TArg1, TArg2>(Type instanceType, TArg0 arg0, TArg1 arg1, TArg2 arg2)
		    where TArg0 : class
		    where TArg1 : class
		    where TArg2 : class;

		/// <inheritdoc cref="Create{T}()"/>
		/// <exception cref="ArgumentNullException">Thrown if any parameter is null.</exception>
		T Create<T, TArg0>(TArg0 arg0)
		    where TArg0 : class;

		/// <inheritdoc cref="Create{T}()"/>
		T Create<T, TArg0, TArg1>(TArg0 arg0, TArg1 arg1)
		    where TArg0 : class
		    where TArg1 : class;

		/// <inheritdoc cref="Create{T}()"/>
		T Create<T, TArg0, TArg1, TArg2>(TArg0 arg0, TArg1 arg1, TArg2 arg2)
		    where TArg0 : class
		    where TArg1 : class
		    where TArg2 : class;
	}
}
