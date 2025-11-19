using System;
using System.Collections.Generic;
using System.Reflection;
using Core.Blueprints.Editor.Serialization;

namespace Core.Blueprints.Editor.Models
{
	/// <summary>
	/// Model of a field of an <see cref="IComponentDefinition"/> that could not be loaded.
	/// </summary>
	public interface IInvalidFieldModel
	{
		/// <summary>
		/// The name of the field that could not be found in the <see cref="ComponentType"/>.
		/// </summary>
		string Name { get; }

		/// <summary>
		/// The type of the <see cref="IComponentDefinition"/> that contains the field.
		/// </summary>
		Type ComponentType { get; }

		/// <summary>
		/// The <see cref="FieldResolvingMethod"/> that should be used to resolve the field.
		/// </summary>
		FieldResolvingMethod ResolvingMethod { get; set; }

		/// <summary>
		/// All available fields of the <see cref="ComponentType"/> that an be used to resolve the missing field.
		/// </summary>
		IEnumerable<FieldInfo> AvailableFields { get; }

		/// <summary>
		/// The field that should be used to resolve the field in case the <see cref="ResolvingMethod"/> is <see cref="FieldResolvingMethod.ChangeField"/>.
		/// </summary>
		FieldInfo ResolvedField { get; set; }
	}
}
