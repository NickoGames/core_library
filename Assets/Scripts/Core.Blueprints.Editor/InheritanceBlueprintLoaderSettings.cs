using System.IO;

namespace Core.Blueprints.Editor
{
	/// <summary>
	/// Settings for the <see cref="EditorInheritanceBlueprintLoader"/>.
	/// </summary>
	public interface InheritanceBlueprintLoaderSettings
	{
		/// <summary>
		/// The directory where the blueprint files are located.
		/// </summary>
		DirectoryInfo BlueprintDirectory { get; }
	}
}
