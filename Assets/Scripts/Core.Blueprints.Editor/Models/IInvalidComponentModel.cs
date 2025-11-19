using System;
using System.Collections.Generic;

namespace Core.Blueprints.Editor.Models
{
	/// <summary>
	/// Model of an <see cref="IComponentDefinition"/> with invalid fields.
	/// </summary>
	public interface IInvalidComponentModel
	{
		/// <summary>
		/// The type of the <see cref="IComponentDefinition"/>.
		/// </summary>
		Type Type { get; }

		/// <summary>
		/// The invalid fields that could not be found for the <see cref="Type"/>.
		/// </summary>
		IEnumerable<IInvalidFieldModel> InvalidFields { get; }
	}
}
