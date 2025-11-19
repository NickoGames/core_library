using System.Collections.Generic;
using UnityEditorInternal;
using UnityEngine;

namespace Unity.Core.Editor.SharedCodeManagement
{
	/// <summary>
	/// Contains list of assemblies that are part of the shared code. <br />
	/// Used by <see cref="SharedCodeSettingsProvider"/> and <see cref="SharedCodeUpdater"/>.
	/// </summary>
	[CreateAssetMenu(fileName = "SharedCodeSettings", menuName = "Settings/Shared Code")]
	[DefaultAssetInstance("Assets/Settings/Editor/SharedCodeSettings.asset")]
	public class SharedCodeSettings : EditorSettings<SharedCodeSettings>
	{
		public IEnumerable<AssemblyDefinitionAsset> AssembliesToCopy => assembliesToCopy;
		[SerializeField]
		private List<AssemblyDefinitionAsset> assembliesToCopy = new List<AssemblyDefinitionAsset>();

	}
}
