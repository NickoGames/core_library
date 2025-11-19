using System.Collections.Generic;
using Core.ECS.States;

namespace Core.ECS.Editor
{
	/// <summary>
	/// Takes care of loading, saving and deleting the <see cref="EcsState"/> for the <see cref="EcsEditorWindow{TModel,TWindow}"/>.
	/// </summary>
	public interface IEcsStateLoader
	{
		IEnumerable<EcsState> LoadAll();

		void Save(EcsState ecsState);

		void Delete(EcsState ecsState);
	}
}
