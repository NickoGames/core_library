using System.IO;
using System.Reflection;
using Core.ECS.States;

namespace Core.ECS.Editor
{
	/// <summary>
	/// Settings of the <see cref="EcsEditorWindow{TModel,TWindow}"/>.
	/// </summary>
	public interface IEcsEditorSettings
	{
		/// <summary>
		/// Location to save and load the blueprint files from.
		/// </summary>
		DirectoryInfo EcsStateDirectory { get; }

		/// <summary>
		/// All assemblies containing the <see cref="IComponentState"/> implementations.
		/// </summary>
		Assembly[] ComponentAssemblies { get; }

		/// <summary>
		/// Can the blueprint of the the <see cref="EntityState"/> be changed?
		/// </summary>
		bool ChangeBlueprints { get; }

		/// <summary>
		/// Can new <see cref="EcsState"/>s be created?
		/// </summary>
		bool CreateEcsStates { get; }

		/// <summary>
		/// Can <see cref="EcsState"/>s be renamed?
		/// </summary>
		bool RenameEcsStates { get; }

		/// <summary>
		/// Can <see cref="EcsState"/>s be deleted?
		/// </summary>
		bool DeleteEcsStates { get; }

		/// <summary>
		/// Can new <see cref="EntityState"/>s be created?
		/// </summary>
		bool CreateEntities { get; }

		/// <summary>
		/// Can <see cref="EntityState"/>s be deleted?
		/// </summary>
		bool DeleteEntities { get; }

		/// <summary>
		/// Can <see cref="IComponentState"/>s of the <see cref="EntityState"/> be edited?
		/// </summary>
		bool EditComponents { get; }
	}
}
