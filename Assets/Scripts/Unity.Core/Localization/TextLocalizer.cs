using System;
using Core.Dependency;
using Core.Localization;
using TMPro;
using Unity.Core.View;
using UnityEngine;
using UnityEngine.UI;

namespace Unity.Core.Localization
{
	/// <summary>
	/// Replaces the text of any <see cref="Text"/> or <see cref="TMP_Text"/> component on the same <see cref="GameObject"/> by a localization of a given <see cref="LocaKey"/>.
	/// </summary>
	/// <remarks>
	/// Automatically finds <see cref="Text"/> or <see cref="TMP_Text"/> components on the same <see cref="GameObject"/> at editor runtime.
	/// </remarks>
	[AddComponentMenu("UI/Text Localizer")]
	[DisallowMultipleComponent]
	[ExecuteAlways]
	public class TextLocalizer : MonoBehaviour, IViewNode
	{
		[HideInInspector]
		[SerializeField]
		private TMP_Text tmpText;

		[HideInInspector]
		[SerializeField]
		private Text uiText;

		/// <summary>
		/// Update the text of <see cref="Text"/> or <see cref="TMP_Text"/> components by a localized string of the new <see cref="LocaKey"/>.
		/// </summary>
		public LocaKey LocaKey
		{
			get => new LocaKey(locaKey);
			set
			{
				locaKey = value.ToString();
				UpdateText();
			}
		}
		[SerializeField]
		protected string locaKey;

		private ILocalizer Localizer { get; set; }

		[Construct]
		private void Construct(ILocalizer localizer)
		{
			Localizer = localizer ?? throw new ArgumentNullException(nameof(localizer));

			UpdateText();
		}

		private void UpdateText()
		{
			string localizedText = Localizer.GetLocalizedText(new LocaKey(locaKey));

			if (tmpText != null)
			{
				tmpText.text = localizedText;
			}

			if (uiText != null)
			{
				uiText.text = localizedText;
			}
		}

#if UNITY_EDITOR
		protected void OnValidate()
		{
			ViewNode.ValidateViewNode(this);

			tmpText = GetComponent<TMP_Text>();

			uiText = GetComponent<Text>();
		}
#endif
	}
}
