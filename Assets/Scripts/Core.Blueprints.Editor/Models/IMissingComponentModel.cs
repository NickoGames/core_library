using System;
using System.Collections.Generic;
using Core.Blueprints.Editor.Serialization;
using Core.Events;

namespace Core.Blueprints.Editor.Models
{
	/// <summary>
	/// Model of an <see cref="IComponentDefinition"/> that could not be loaded.
	/// </summary>
	public interface IMissingComponentModel
	{
		/// <summary>
		/// Will be called whenever the <see cref="InvalidFields"/> changed.
		/// </summary>
		IEvent<IEnumerable<IInvalidFieldModel>> OnInvalidFieldsChanged { get; }

		/// <summary>
		/// The name of the <see cref="IComponentDefinition"/> that could not be loaded.
		/// </summary>
		string Name { get; }

		/// <summary>
		/// The <see cref="ComponentResolvingMethod"/> that should be used to resolve the field.
		/// </summary>
		ComponentResolvingMethod ResolvingMethod { get; set; }

		/// <summary>
		/// All available types of <see cref="IComponentDefinition"/> that can be used to resolve the missing component.
		/// </summary>
		IEnumerable<Type> AvailableTypes { get; }

		/// <summary>
		/// The type that should be used to resolve the component in case the <see cref="ResolvingMethod"/> is <see cref="ComponentResolvingMethod.ChangeType"/>.
		/// </summary>
		Type ResolvedType { get; set; }

		/// <summary>
		/// All invalid fields that cannot be found in the <see cref="ResolvedType"/>.
		/// </summary>
		IEnumerable<IInvalidFieldModel> InvalidFields { get; }
	}
}
