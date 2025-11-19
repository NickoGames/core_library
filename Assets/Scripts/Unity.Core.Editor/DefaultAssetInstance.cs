using System;
using UnityEngine;

namespace Unity.Core.Editor
{
	/// <summary>
	/// Specifies the default path of an <see cref="ScriptableObject"/> instance in the project.
	/// </summary>
	public class DefaultAssetInstance : Attribute
	{
		public string AssetPath { get; }

		public DefaultAssetInstance(string assetPath)
		{
			AssetPath = assetPath;
		}
	}
}
