using System.Collections.Generic;
using Core.Blueprints;
using Core.Blueprints.Editor;
using Core.Blueprints.Editor.Models;
using Core.ECS.States;
using Core.Events;

namespace Core.ECS.Editor.Models
{
	/// <summary>
	/// Model of an <see cref="EntityState"/>.
	/// </summary>
	/// <remarks>
	/// This model will automatically update based on the <see cref="IBlueprintModel"/> in the <see cref="BlueprintEditorWindow{TModel,TWindow}"/>.<br/>
	/// If the components changes or is deleted, the <see cref="EcsState"/> will update according to the change.
	/// </remarks>
	public interface IEntityStateModel
	{
		/// <summary>
		/// Will be called when the selection of the entity in the <see cref="EcsEditorWindow{TModel,TWindow}"/> changed.
		/// </summary>
		IEvent<IEntityStateModel, bool> OnSelectionChanged { get; }

		/// <summary>
		/// Will be called when the <see cref="BlueprintId"/> was changed.
		/// </summary>
		IEvent OnBlueprintChanged { get; }

		/// <summary>
		/// Will be called when the <see cref="EntityState"/> is deleted.
		/// </summary>
		IEvent<IEntityStateModel> OnDelete { get; }

		/// <summary>
		/// Id of the <see cref="EntityState"/>.
		/// </summary>
		EntityId Id { get; set; }

		/// <summary>
		/// <see cref="BlueprintId"/> of the <see cref="EntityState"/>.
		/// </summary>
		/// <remarks>
		/// Changing the blueprint will call the <see cref="OnBlueprintChanged"/> event.<br/>
		/// Furthermore the components will be updated according to the defined <see cref="IComponentDefinition"/>s of the <see cref="Blueprint"/>.
		/// </remarks>
		BlueprintId BlueprintId { get; set; }

		/// <summary>
		/// Name of the <see cref="EcsState"/> (will be generated since they do not have a name).
		/// </summary>
		string Name { get; }

		/// <summary>
		/// True if the state is selected in the <see cref="EcsEditorWindow{TModel,TWindow}"/>.
		/// </summary>
		bool IsSelected { get; set; }

		/// <summary>
		/// All components of the <see cref="EntityState"/>.
		/// </summary>
		IEnumerable<IComponentStateModel> Components { get; }

		/// <summary>
		/// Deletes the <see cref="EntityState"/>.
		/// </summary>
		/// <remarks>
		/// This will call the <see cref="OnDelete"/> event.
		/// </remarks>
		void Delete();

		/// <summary>
		/// This will compare the component states with the components in the blueprint and check for missing component states or unused component states.
		/// </summary>
		void ValidateComponents();
	}
}
