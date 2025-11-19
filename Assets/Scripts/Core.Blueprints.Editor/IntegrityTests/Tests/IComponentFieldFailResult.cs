using Core.Blueprints.Editor.Models;

namespace Core.Blueprints.Editor.IntegrityTests.Tests
{
	/// <summary>
	/// Fail result for all kinds of <see cref="FieldTest{TComponent,TReadOnlyComponent,TFieldValue}"/>s.
	/// </summary>
	public interface IFieldTestFailResult : IComponentTestFailResult
	{
		/// <summary>
		/// The <see cref="IFieldModel"/> of the field that has been tested.
		/// </summary>
		IFieldModel Field { get; }
	}
}
