using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Unity.Core.Editor
{
	/// <summary>
	/// Base class for custom unity editor settings.<br/>
	/// Takes care of loading and creating the settings asset as <see cref="ScriptableObject"/>.
	/// </summary>
	/// <remarks>
	/// If you want to use the <see cref="DefaultInstance"/> you need to use the <see cref="DefaultAssetInstance"/> attribute on the <see cref="TSettings"/> class.
	/// </remarks>
	public abstract class EditorSettings<TSettings> : ScriptableObject
		where TSettings : EditorSettings<TSettings>, new()
	{
		/// <summary>
		/// The default instance of the <see cref="TSettings"/> in the project.
		/// </summary>
		/// <remarks>
		/// The instance will be created in case it does not exist in the project.<br/>
		/// The <see cref="TSettings"/> class requires the <see cref="DefaultAssetInstance"/> attribute in order to load the default asset!
		/// </remarks>
		/// <exception cref="ArgumentException">In case the <see cref="TSettings"/> does not have the <see cref="DefaultInstance"/> attribute.</exception>
		public static TSettings DefaultInstance
		{
			get
			{
				if (defaultInstance != null)
				{
					return defaultInstance;
				}

				var defaultAssetAttribute = typeof(TSettings).GetCustomAttribute<DefaultAssetInstance>();
				if (defaultAssetAttribute is null)
				{
					throw new ArgumentException(
						$"{typeof(TSettings).Name} has no {nameof(DefaultAssetInstance)} attribute. The {nameof(DefaultInstance)} cannot be loaded.");
				}

				defaultInstance = LoadOrCreateSettings(defaultAssetAttribute.AssetPath);
				return defaultInstance;
			}
		}
		private static TSettings defaultInstance;

		/// <summary>
		/// Does the <see cref="TSettings"/> have an default instance?
		/// </summary>
		public static bool HasDefaultInstance => typeof(TSettings).GetCustomAttribute<DefaultAssetInstance>() != null;

		/// <summary>
		/// Loads a <see cref="TSettings"/> from the given path.
		/// </summary>
		/// <returns>True if a <see cref="TSettings"/> asset was found at the <see cref="settingsPath"/>.</returns>
		public static bool TryLoadSettings(string settingsPath, out TSettings settings)
		{
			settings = AssetDatabase.LoadAssetAtPath<TSettings>(settingsPath);

			return settings != null;
		}

		/// <summary>
		/// Creates a <see cref="TSettings"/> asset at <see cref="settingsPath"/>.
		/// </summary>
		/// <returns>False, if an asset already exists at <see cref="settingsPath"/>.</returns>
		public static bool TryCreateSettings(string settingsPath, out TSettings settings)
		{
			if (AssetDatabase.LoadAssetAtPath<TSettings>(settingsPath))
			{
				settings = null;
				return false;
			}

			settings = CreateInstance<TSettings>();

			AssetDatabase.CreateAsset(settings, settingsPath);
			AssetDatabase.SaveAssets();

			return true;
		}

		/// <summary>
		/// Creates a <see cref="TSettings"/> asset at <see cref="settingsPath"/>.
		/// </summary>
		/// <exception cref="InvalidOperationException">In case an asset already exists at the <see cref="settingsPath"/></exception>
		public static TSettings CreateSettings(string settingsPath)
		{
			if (!TryCreateSettings(settingsPath, out TSettings settings))
			{
				throw new InvalidOperationException($"{typeof(TSettings).Name} already exist at {settingsPath}.");
			}

			return settings;
		}

		/// <summary>
		/// Loads a <see cref="TSettings"/> from the <see cref="settingsPath"/> or
		/// Creates a new <see cref="TSettings"/> asset at <see cref="settingsPath"/> if no asset exists yet.
		/// </summary>
		/// <returns>Loaded or created <see cref="TSettings"/></returns>
		public static TSettings LoadOrCreateSettings(string settingsPath)
		{
			return TryLoadSettings(settingsPath, out TSettings loadedSettings)
				       ? loadedSettings
				       : CreateSettings(settingsPath);
		}
	}
}
