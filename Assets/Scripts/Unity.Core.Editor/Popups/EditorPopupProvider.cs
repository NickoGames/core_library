using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Unity.Core.Editor.Popups
{
	/// <summary>
	/// Provides methods to create different <see cref="IEditorPopup"/>s.
	/// </summary>
	public static class EditorPopupProvider
	{
		private static readonly Dictionary<IEditorPopup, CreateCallback> pendingPopups =
			new Dictionary<IEditorPopup, CreateCallback>();

#region Default Popup
		/// <summary>
		/// Creates a new <see cref="IDefaultPopup"/>.
		/// </summary>
		public static void CreateDefaultPopup(
			DefaultPopupConfiguration configuration,
			Action<IDefaultPopup> onPopupCreated = null)
		{
			CreatePopupInternal<DefaultEditorPopup, IDefaultPopup, IDefaultPopupConfiguration>(
				configuration,
				onPopupCreated);
		}
#endregion

#region Context Button Popup
		/// <summary>
		/// Creates a new <see cref="IContextButtonPopup"/>.
		/// </summary>
		public static void CreateContextButtonPopup(Action<IContextButtonPopup> onPopupCreated = null)
		{
			CreateContextButtonPopup(new ContextButtonPopupConfiguration(), onPopupCreated);
		}

		/// <summary>
		/// Creates a new <see cref="IContextButtonPopup"/>.
		/// </summary>
		public static void CreateContextButtonPopup(
			ContextButtonPopupConfiguration configuration,
			Action<IContextButtonPopup> onPopupCreated = null)
		{
			CreatePopupInternal<ContextButtonPopup, IContextButtonPopup, ContextButtonPopupConfiguration>(
				configuration,
				onPopupCreated);
		}
#endregion

#region Search Popup
		/// <summary>
		/// Creates a new <see cref="ISearchPopup"/>.
		/// </summary>
		public static void CreateSearchPopup(Action<ISearchPopup> onPopupCreated = null)
		{
			CreateSearchPopup(new SearchPopupConfiguration(), onPopupCreated);
		}

		/// <summary>
		/// Creates a new <see cref="ISearchPopup"/>.
		/// </summary>
		public static void CreateSearchPopup(
			SearchPopupConfiguration configuration,
			Action<ISearchPopup> onPopupCreated = null)
		{
			CreatePopupInternal<SearchPopup, ISearchPopup, SearchPopupConfiguration>(configuration, onPopupCreated);
		}
#endregion

#region String Input Popup
		/// <summary>
		/// Creates a new <see cref="IStringInputPopup"/>.
		/// </summary>
		public static void CreateStringInputPopup(Action<IStringInputPopup> onPopupCreated = null)
		{
			CreateStringInputPopup(new StringInputPopupConfiguration(), onPopupCreated);
		}

		/// <summary>
		/// Creates a new <see cref="IStringInputPopup"/>.
		/// </summary>
		public static void CreateStringInputPopup(
			StringInputPopupConfiguration configuration,
			Action<IStringInputPopup> onPopupCreated = null)
		{
			CreatePopupInternal<StringInputPopup, IStringInputPopup, StringInputPopupConfiguration>(
				configuration,
				onPopupCreated);
		}
#endregion

#region Helper
		private static void CreatePopupInternal<TPopup, TCallbackPopup, TConfiguration>(
			TConfiguration configuration,
			Action<TCallbackPopup> onPopupCreated)
			where TPopup : BaseEditorPopup<TConfiguration>, TCallbackPopup, new()
			where TConfiguration : IReadOnlyPopupConfiguration
		{
			var instance = ScriptableObject.CreateInstance<TPopup>();
			if (onPopupCreated != null)
			{
				pendingPopups.Add(instance, new CreateCallback(onPopupCreated.Method, onPopupCreated.Target));
				instance.OnPopupReady.Register(PopupReady);
			}

			instance.Initialize(configuration);
		}

		private static void PopupReady(IEditorPopup popup)
		{
			pendingPopups[popup].Invoke(popup);
			pendingPopups.Remove(popup);
		}

		private struct CreateCallback
		{
			private MethodInfo methodInfo;
			private object target;

			public CreateCallback(MethodInfo methodInfo, object target)
			{
				this.methodInfo = methodInfo;
				this.target = target;
			}

			public void Invoke(IEditorPopup popup)
			{
				methodInfo.Invoke(target, new[] { popup });
			}
		}
#endregion
	}
}
