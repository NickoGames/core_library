using System.Collections.Generic;
using Core.Events;

namespace Core.Blueprints.Editor.Models
{
	public interface IBlueprintCatalogModel
	{
		/// <summary>
		/// Will be called right after the editor data was reloaded.
		/// </summary>
		IEvent OnDataReloaded { get; }

		/// <summary>
		/// Called when a new blueprint was created.
		/// </summary>
		IEvent<IBlueprintModel> OnBlueprintCreated { get; }

		/// <summary>
		/// Called when a blueprint was deleted.
		/// </summary>
		IEvent<IBlueprintModel> OnBlueprintDeleted { get; }

		/// <summary>
		/// All <see cref="IInvalidComponentModel"/> that contain missing fields.
		/// </summary>
		IEnumerable<IInvalidComponentModel> InvalidComponents { get; }

		/// <summary>
		/// All <see cref="IMissingComponentModel"/> of missing components.
		/// </summary>
		IEnumerable<IMissingComponentModel> MissingComponents { get; }

		/// <summary>
		/// Gets all defined <see cref="IBlueprintModel"/>.
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		IBlueprintModel GetBlueprint(BlueprintId id);

		/// <summary>
		/// Tries to get the blueprint model for the given id.
		/// </summary>
		/// <param name="id">Id of the blueprint.</param>
		/// <param name="blueprint">the model of the blueprint.</param>
		/// <returns>True if a model was found.</returns>
		bool TryGetBlueprint(BlueprintId id, out IBlueprintModel blueprint);

		/// <summary>
		/// Gets all defined <see cref="IBlueprintModel"/>.
		/// </summary>
		/// <param name="searchFilter">Type of blueprints to get.</param>
		/// <returns>
		///	The defined <see cref="IBlueprintModel"/>.
		/// </returns>
		IEnumerable<IBlueprintModel> GetBlueprints(BlueprintSearchFilter searchFilter = BlueprintSearchFilter.All);

		/// <summary>
		/// Determines whether there already is an blueprint with the given name or not.
		/// </summary>
		/// <param name="name">Name of the blueprint.</param>
		/// <returns>True if there already is a blueprint with the given name.</returns>
		bool HasBlueprintWithName(string name);

		/// <summary>
		/// Returns true if there is a blueprint with the given id.
		/// </summary>
		bool HasBlueprintWithId(BlueprintId id);

		/// <summary>
		/// Creates a new blueprint.
		/// </summary>
		/// <returns>Created <see cref="IBlueprintModel"/></returns>
		/// <remarks>
		///	This will invoke the <see cref="OnBlueprintCreated"/> event.
		/// </remarks>
		IBlueprintModel CreateBlueprint();

		/// <summary>
		/// Creates a new blueprint.
		/// </summary>
		/// <param name="parentBlueprint">The blueprint to set as parent.</param>
		/// <returns>Created <see cref="IBlueprintModel"/></returns>
		/// <remarks>
		/// This will invoke the <see cref="OnBlueprintCreated"/> event.
		/// </remarks>
		IBlueprintModel CreateBlueprint(IBlueprintModel parentBlueprint);

		/// <summary>
		/// Creates a new blueprint with the given name.
		/// </summary>
		/// <param name="parentBlueprint">The blueprint to set as parent.</param>
		/// <param name="blueprintName">The name of the new blueprint.</param>
		/// <returns>Created <see cref="IBlueprintModel"/></returns>
		/// <remarks>
		/// This will invoke the <see cref="OnBlueprintCreated"/> event.
		/// </remarks>
		IBlueprintModel CreateBlueprint(
			IBlueprintModel parentBlueprint,
			string blueprintName);

		/// <summary>
		/// Creates a new blueprint variant.
		/// </summary>
		/// <returns>Created <see cref="IBlueprintModel"/></returns>
		/// <param name="parent">Parent to create the variant from.</param>
		IBlueprintModel CreateVariant(IBlueprintModel parent);

		/// <summary>
		/// Creates a new blueprint variant. <br/>
		/// Uses given <see cref="VariantId"/> instead of automated.
		/// </summary>
		/// <param name="parent">Parent</param>
		/// <param name="variantId"><see cref="VariantId"/> override</param>
		/// <returns>Created <see cref="IBlueprintModel"/></returns>
		IBlueprintModel CreateVariant(IBlueprintModel parent, VariantId variantId);

		/// <summary>
		/// Duplicates a blueprint.
		/// </summary>
		/// <remarks>
		///	This will invoke the <see cref="OnBlueprintCreated"/> event.
		/// </remarks>
		IBlueprintModel DuplicateBlueprint(IBlueprintModel blueprint);

		/// <summary>
		/// Deletes the blueprint.
		/// </summary>
		/// <remarks>
		/// This will call the <see cref="OnBlueprintDeleted"/> event.
		/// </remarks>
		void DeleteBlueprint(IBlueprintModel blueprint);

		/// <summary>
		/// Triggers a complete data reload. <br/>
		/// All <see cref="IBlueprintModel"/> will be disposed and new models will be created.
		/// </summary>
		/// <remarks>
		/// Will invoke the <see cref="OnDataReloaded"/> event.
		/// </remarks>
		void Reload();

		/// <summary>
		/// Resolves the <see cref="InvalidComponents"/> and <see cref="MissingComponents"/>.
		/// </summary>
		/// <remarks>
		/// This will reload the blueprints and call the <see cref="OnDataReloaded"/> event.
		/// </remarks>
		void Resolve();
	}
}
