using System;
using Unity.Core.View;
using UnityEngine;

namespace Unity.Core.SmartList
{
	/// <summary>
	/// And item of the <see cref="BaseSmartList"/>.
	/// </summary>
	/// <remarks>
	/// This item is just a container of the content to display. The content can be loaded using the <see cref="LoadContent{TContent}"/> method.
	/// </remarks>
	public interface ISmartListItem : IView
	{
		/// <summary>
		/// The <see cref="UnityEngine.RectTransform"/> of the item.
		/// </summary>
		/// <remarks>
		/// Since the <see cref="BaseSmartList"/> is using the legacy UI, the items need to have an <see cref="UnityEngine.RectTransform"/>.
		/// </remarks>
		RectTransform RectTransform { get; }

		/// <summary>
		/// Loads content of list item.
		/// </summary>
		void LoadContent<TContent>(
			PrefabViewReference<TContent> contentReference,
			Action<TContent> onContentLoadedCallback) 
			where TContent : class, IView;
	}
}
