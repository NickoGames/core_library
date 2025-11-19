using System;
using System.Collections.Generic;
using System.Reflection;
using Core.Blueprints.Inheritance;

namespace Core.Blueprints.Editor.Models
{
	/// <summary>
	/// Model of a <see cref="IComponentDefinition"/> of a <see cref="InheritanceBlueprintDefinition"/>.
	/// </summary>
	public interface IComponentModel
	{
		// TODO: This should not be disposed!
		/// <summary>
		/// The definition of the component.
		/// </summary>
		IComponentDefinition Definition { get; }

		/// <summary>
		/// The type of the component definition.
		/// </summary>
		Type DefinitionType { get; }

		/// <summary>
		/// The name of the component.
		/// </summary>
		string ComponentName { get; }

		/// <summary>
		/// The blueprint that owns the component.
		/// </summary>
		IBlueprintModel Owner { get; }

		/// <summary>
		/// The fields of the component.
		/// </summary>
		IEnumerable<IFieldModel> Fields { get; }

		/// <summary>
		/// The amount of fields the component has.
		/// </summary>
		int FieldCount { get; }

		/// <summary>
		/// The inheritance chain of this component from children to parent.
		/// </summary>
		IComponentModel[] InheritanceChain { get; }

		/// <summary>
		/// Is the component inherited from another blueprint?
		/// </summary>
		bool IsInherited { get; }

		/// <summary>
		/// Tries to get the <see cref="IFieldModel"/> for the given <see cref="fieldInfo"/> of the component.<br/>
		/// </summary>
		/// <remarks>
		/// This only return true if the <see cref="fieldInfo"/> is a field of the <see cref="IComponentDefinition"/> that the model holds.
		/// </remarks>
		bool TryGetField(FieldInfo fieldInfo, out IFieldModel field);
	}
}
