using Core.Localization;
using Unity.Core.Localization;
using UnityEngine;

namespace Unity.Core.Editor.Localization
{
	[CreateAssetMenu(fileName = nameof(LocalizationConfiguration), menuName = "Settings/Localization")]
	[DefaultAssetInstance("Assets/Settings/Editor/LocalizationSettings.asset")]
	public class LocalizationSettings : EditorSettings<LocalizationSettings>
	{
		public LanguageId DefaultLanguageId
		{
			get => LanguageId.FromString(defaultLanguageId);
			set => defaultLanguageId = value.ToString();
		}
		[SerializeField]
		private string defaultLanguageId;
		 
		/// <summary>
		/// The <see cref="LocalizationConfiguration"/> used by the game at runtime.
		/// </summary>
		[SerializeField]
		public LocalizationConfiguration configuration;
	}
}
