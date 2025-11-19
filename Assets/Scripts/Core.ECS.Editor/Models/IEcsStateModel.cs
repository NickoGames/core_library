using System.Collections.Generic;
using Core.Blueprints;
using Core.ECS.States;
using Core.Events;

namespace Core.ECS.Editor.Models
{
	/// <summary>
	/// Model of an <see cref="EcsState"/>.
	/// </summary>
	public interface IEcsStateModel
	{
		/// <summary>
		/// Will be called when the <see cref="Name"/> changed.
		/// </summary>
		IEvent<string> OnNameChanged { get; }

		/// <summary>
		/// Will be called when a new <see cref="IEntityStateModel"/> was created.
		/// </summary>
		IEvent<IEntityStateModel> OnEntityCreated { get; }

		/// <summary>
		/// Will be called when the <see cref="SelectedEntity"/> changed.
		/// </summary>
		IEvent<IEntityStateModel> OnSelectedEntityChanged { get; }

		/// <summary>
		/// Will be called when the state is deleted.
		/// </summary>
		IEvent<IEcsStateModel> OnDelete { get; }

		/// <summary>
		/// Will be called after <see cref="IsSelected"/> changed.
		/// </summary>
		IEvent<IEcsStateModel, bool> OnSelectionChanged { get; }

		/// <summary>
		/// Id of the <see cref="EcsState"/>.
		/// </summary>
		EcsStateId Id { get; }

		/// <summary>
		/// Name of the <see cref="EcsState"/>.
		/// </summary>
		/// <remarks>
		/// Changing this will call the <see cref="OnNameChanged"/> event.
		/// </remarks>
		string Name { get; set; }

		/// <summary>
		/// True if the <see cref="EcsState"/> has entities.
		/// </summary>
		bool HasEntities { get; }

		/// <summary>
		/// All entities of the <see cref="EcsState"/>.
		/// </summary>
		IEnumerable<IEntityStateModel> Entities { get; }

		/// <summary>
		/// The tags of the entity
		/// </summary>
		string[] Tags { get; set; }

		/// <summary>
		/// The currently selected entity.
		/// </summary>
		IEntityStateModel SelectedEntity { get; }

		/// <summary>
		/// Is the state currently selected in the <see cref="EcsEditorWindow{TModel,TWindow}"/>.
		/// </summary>
		/// <remarks>
		/// This will call the <see cref="OnSelectionChanged"/> event.
		/// </remarks>
		bool IsSelected { get; set; }

		/// <summary>
		/// Creates a new <see cref="IEntityStateModel"/> with the given <see cref="BlueprintId"/>.
		/// </summary>
		/// <remarks>
		/// This will call the <see cref="OnEntityCreated"/> event.
		/// </remarks>
		void CreateEntity(BlueprintId blueprintId);

		/// <summary>
		/// Returns the <see cref="IEntityStateModel"/> for the given <see cref="Entity"/>.
		/// </summary>
		bool TryGetEntity(EntityId entityId, out IEntityStateModel entity);

		/// <summary>
		/// Returns true if the <see cref="EcsState"/> has the given tag.
		/// </summary>
		bool HasTag(string tag);

		/// <summary>
		/// Deletes the <see cref="EcsState"/>.
		/// </summary>
		/// <remarks>
		/// This will call the <see cref="OnDelete"/> event.
		/// </remarks>
		void Delete();
	}
}
