using System;
using System.Collections.Generic;

namespace Core.Dependency
{
	/// <summary>
	/// Dependencies are injected into functions of a class instance associated with this attribute, when <see cref="DependencyContainer.Inject"/> is called for that instance.<br/>
	/// Associated function's <b>parameters</b> are interpreted as dependencies and will get injected.<br/>
	/// Associated function's <b>return value</b> is interpreted as a child of the class instance and will receive an injection, too. If the return type is an <see cref="IEnumerable{T}"/>, all elements are interpreted as children and will receive an injection.<br/>
	/// Associated function's <b>out parameters</b> are interpreted as additional dependencies hosted by the class instance. These are available for injection into the children of the class instance.<br/>
	/// </summary>
	[AttributeUsage(AttributeTargets.Method)]
	public class ConstructAttribute : Attribute { }
}
