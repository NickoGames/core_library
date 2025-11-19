using System.IO;
using UnityEngine;

namespace Unity.Core
{
	/// <summary>
	/// Serializable folder path with custom PropertyDrawer and Renderer.<br/>
	/// The path is always stored relative to the <see cref="Application.dataPath"/>.
	/// </summary>
	/// <remarks>
	///	This type can be used in the default unity inspector as well as in the UI Builder.
	/// </remarks>
	[System.Serializable]
	public struct FolderPath
	{
		[SerializeField]
		private string stringPath;

		/// <summary>
		/// True if the folder exists.
		/// </summary>
		/// <remarks>
		/// The selected folder might be deleted and therefore wont exist anymore.
		/// </remarks>
		public bool IsValid => Directory.Exists(stringPath);

		public FolderPath(string stringPath)
		{
			this.stringPath = stringPath;
		}

		/// <summary>
		/// Gets the string path of the folder.
		/// </summary>
		/// <returns>The string path of the folder.</returns>
		/// <exception cref="DirectoryNotFoundException">If the folder does not exist anymore.</exception>
		public string GetPath()
		{
			if (!IsValid)
			{
				throw new DirectoryNotFoundException(stringPath);
			}

			return stringPath;
		}

		/// <summary>
		/// Tries to get the path of the folder.
		/// </summary>
		/// <param name="path">The path of the folder.</param>
		/// <returns>True if the folder exists.</returns>
		public bool TryGetPath(out string path)
		{
			if (IsValid)
			{
				path = stringPath;
				return true;
			}

			path = string.Empty;
			return false;
		}

		/// <summary>
		/// Overrides the value of the path.
		/// </summary>
		public void OverrideValue(string value)
		{
			stringPath = value;
		}
	}
}
