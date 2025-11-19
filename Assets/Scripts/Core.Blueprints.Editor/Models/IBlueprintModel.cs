using System;
using System.Collections.Generic;
using Core.Events;
using Core.Blueprints.Inheritance;

namespace Core.Blueprints.Editor.Models
{
	/// <summary>
	/// Model of an <see cref="InheritanceBlueprintDefinition"/>.
	/// </summary>
	public interface IBlueprintModel
	{
		/// <summary>
		/// Will be called when the <see cref="Name"/> was changed.
		/// </summary>
		IEvent<string> OnNameChanged { get; }

		/// <summary>
		/// Will be called in case <see cref="ChildCount"/> changed.
		/// </summary>
		IEvent<int> OnChildCountChanged { get; }

		/// <summary>
		/// Will be called in case <see cref="VariantCount"/> changed.
		/// </summary>
		IEvent<int> OnVariantCountChanged { get; }

		/// <summary>
		/// Will be called when the <see cref="VariantId"/> was changed.
		/// </summary>
		IEvent<VariantId> OnVariantIdChanged { get; }

		/// <summary>
		/// Will be called when a new component was created.
		/// </summary>
		IEvent<IComponentModel> OnComponentCreated { get; }

		/// <summary>
		/// Will be called when component was deleted.
		/// </summary>
		IEvent<IComponentModel> OnComponentDeleted { get; }

		/// <summary>
		/// Will be called when the parent has changed.
		/// </summary>
		IEvent<IBlueprintModel> OnParentChanged { get; }

		/// <summary>
		/// Id of the blueprint.
		/// </summary>
		BlueprintId Id { get; }

		/// <summary>
		/// Id of the blueprint.
		/// </summary>
		BlueprintId ParentId { get; }

		/// <summary>
		/// Variant Id of the blueprint.<br/>
		/// The parent is the base of the variant. If the variant id is <see cref="VariantId.Invalid"/>, the blueprint is not a variant.
		/// </summary>
		/// <remarks>
		/// The variant id wont be changed if there is already another variant with the same id.
		/// </remarks>
		VariantId VariantId { get; set; }

		/// <summary>
		/// True if the blueprint is a variant of another blueprint.
		/// </summary>
		bool IsVariant { get; }

		/// <summary>
		/// The children inheriting from this blueprint.
		/// </summary>
		IEnumerable<IBlueprintModel> Children { get; }

		/// <summary>
		/// The total amount of children.
		/// </summary>
		int ChildCount { get; }

		/// <summary>
		/// All defined variants of this blueprint model.
		/// </summary>
		IEnumerable<IBlueprintModel> Variants { get; }

		/// <summary>
		/// The total amount of variances of the blueprint.
		/// </summary>
		int VariantCount { get; }

		/// <summary>
		/// The amount of components the blueprint has.
		/// </summary>
		int ComponentCount { get; }

		/// <summary>
		/// Unique name of the blueprint-
		/// </summary>
		/// <remarks>
		/// Settings the name will call the <see cref="OnNameChanged"/> event.<br/>
		/// The name wont be changed if there is already another blueprint with the same name.
		/// </remarks>
		string Name { get; set; }

		/// <summary>
		/// The parent of the blueprint.
		/// </summary>
		IBlueprintModel GetParent();

		/// <summary>
		/// Gets all components of the blueprint.
		/// </summary>
		/// <returns>The components of the blueprint.</returns>
		IEnumerable<IComponentModel> GetComponents();

		/// <summary>
		/// Tries to get the component for the given definition type.
		/// </summary>
		/// <param name="definitionType">Type of the <see cref="IComponentDefinition"/>.</param>
		/// <param name="componentModel">The model of the component.</param>
		/// <returns>True if a component for the given type was found.</returns>
		bool TryGetComponent(Type definitionType, out IComponentModel componentModel);

		/// <summary>
		/// Determines whether the blueprint has a component with the given <see cref="IComponentDefinition"/> type.
		/// </summary>
		/// <param name="definitionType">Type of the <see cref="IComponentDefinition"/>.</param>
		/// <returns>True if the blueprint has a component with the given <see cref="IComponentDefinition"/> type.</returns>
		bool HasComponentWithDefinitionType(Type definitionType);

		/// <summary>
		/// Adds a new component to the blueprint.
		/// </summary>
		/// <param name="definitionType">Type of the <see cref="IComponentDefinition"/>.</param>
		/// <remarks>
		///	This will invoke the <see cref="OnComponentCreated"/> event.<br/>
		/// The component wont be created it there already is a component with this type.
		/// </remarks>
		void CreateComponent(Type definitionType);

		/// <summary>
		/// Creates a new component to the blueprint or moves the existing component to the given index.
		/// </summary>
		/// <param name="definitionType">Type of the <see cref="IComponentDefinition"/>.</param>
		/// <param name="index">Index of create the component at.</param>
		/// <remarks>
		///	This will invoke the <see cref="OnComponentCreated"/> event if a new component was created..
		/// </remarks>
		void CreateOrMoveComponent(Type definitionType, int index);

		/// <summary>
		/// Deletes the given component from the blueprint.
		/// </summary>
		/// <param name="componentModel">The component to remove.</param>
		/// <remarks>
		///	This will invoke the <see cref="OnComponentDeleted"/> event.
		/// </remarks>
		void DeleteComponent(IComponentModel component);

		/// <summary>
		/// Deletes the component for the given definition type.
		/// </summary>
		/// <param name="definitionType">Type of the <see cref="IComponentDefinition"/>.</param>
		void DeleteComponent(Type definitionType);

		/// <summary>
		/// Parents the blueprint to the given blueprint.
		/// </summary>
		/// <param name="parent">The new parent blueprint</param>
		/// <remarks>
		/// The blueprint will be un-parented if the parent is null.
		/// </remarks>
		void SetParent(IBlueprintModel parent);

		/// <summary>
		/// Checks if the blueprint is a child or variant of a given blueprint.
		/// </summary>
		/// <param name="parent">Parent to check.</param>
		/// <returns>True if the blueprint is a child or variant of the given blueprint.</returns>
		bool IsChildOf(IBlueprintModel parent);

		/// <summary>
		/// Checks if the blueprint has a variant with the given id.
		/// </summary>
		/// <param name="variantId">The id to check.</param>
		/// <returns>True if the blueprint has a variant with the id.</returns>
		bool HasVariantWithId(VariantId variantId);
	}
}
