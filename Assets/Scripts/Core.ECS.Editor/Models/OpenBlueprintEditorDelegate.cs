using Core.Blueprints;
using Core.Blueprints.Editor;

namespace Core.ECS.Editor.Models
{
	/// <summary>
	/// Delegate to open an <see cref="BlueprintEditor"/> with the selected <see cref="BlueprintId"/>.
	/// </summary>
	public delegate void OpenBlueprintEditorDelegate(BlueprintId blueprintId);
}
