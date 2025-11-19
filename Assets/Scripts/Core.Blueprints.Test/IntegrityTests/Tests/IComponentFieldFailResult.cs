using System.Reflection;

namespace Core.Blueprints.Test.IntegrityTests.Tests
{
	/// <summary>
	/// Fail result for all kinds of <see cref="ComponentFieldTest{TComponent,TFieldValue}"/>s.
	/// </summary>
	public interface IComponentDefinitionFieldFailResult : IComponentDefinitionFailResult
	{
		/// <summary>
		/// The <see cref="FieldInfo"/> of the field that has been tested.
		/// </summary>
		FieldInfo Field { get; }
	}
}
