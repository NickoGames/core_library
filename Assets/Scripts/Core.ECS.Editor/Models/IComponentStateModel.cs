using System;
using System.Collections.Generic;
using Core.ECS.States;

namespace Core.ECS.Editor.Models
{
	/// <summary>
	/// Model of <see cref="IComponentState"/>
	/// </summary>
	public interface IComponentStateModel
	{
		/// <summary>
		/// Type of the <see cref="IComponentState"/>.
		/// </summary>
		Type ComponentStateType { get; }

		/// <summary>
		/// Name of the <see cref="IComponentState"/>.
		/// </summary>
		string Name { get; }

		IComponentState ComponentState { get; }

		/// <summary>
		/// Folding of the component in the <see cref="Inspector"/>.
		/// </summary>
		bool IsUnfolded { get; set; }

		/// <summary>
		/// All fields of the component.
		/// </summary>
		IEnumerable<IFieldModel> Fields { get; }

		/// <summary>
		/// The amount of fields in the component.
		/// </summary>
		int FieldCount { get; }
	}
}
