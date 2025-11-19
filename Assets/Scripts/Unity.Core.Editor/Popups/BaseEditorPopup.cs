using System;
using Core.Events;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Unity.Core.Editor.Popups
{
	/// <inheritdoc cref="IEditorPopup"/>
	internal abstract class BaseEditorPopup<TConfiguration> : EditorWindow, IEditorPopup
		where TConfiguration : IReadOnlyPopupConfiguration
	{
		/// <inheritdoc />
		public IMultiRegisterEvent OnClosed => onClosed;
		private MultiRegisterEvent onClosed = new();

		/// <summary>
		/// Will be called right after the GUI was created and the popup is ready.
		/// </summary>
		public IMultiRegisterEvent<IEditorPopup> OnPopupReady => onPopupReady;
		private MultiRegisterEvent<IEditorPopup> onPopupReady = new();

		/// <inheritdoc />
		public bool IsOpen => !isClosed;

		/// <inheritdoc />
		public VisualElement Root => rootVisualElement;

		/// <summary>
		/// The configuration provided for the popup.
		/// </summary>
		protected TConfiguration Configuration { get; private set; }

		private bool isClosed;
		private bool focusLost;
		private IEditorPopup focusedPopup;

#region Initialization
		public void Initialize(TConfiguration configuration)
		{
			Configuration = configuration;
		
			Rect rect = CreateRect(configuration);
			position = rect;
			minSize = rect.size;
			maxSize = rect.size;
			titleContent = new GUIContent(configuration.WindowTitle);

			switch (configuration.Mode)
			{
				case PopupMode.Seamless:
					ShowPopup();
					break;
				case PopupMode.Windowed:
					ShowUtility();
					break;
				case PopupMode.Modal:
					ShowModal();
					break;
				default:
					throw new ArgumentOutOfRangeException();
			}
		}

		private static Rect CreateRect(TConfiguration configuration)
		{
			var position = new Vector2(configuration.Width, configuration.Height);

			if (configuration.MouseAlignment == PopupMouseAlignment.None)
			{
				return new Rect(
					configuration.Position,
					position);
			}

			return ConvertToRect(
				position,
				configuration.MouseAlignment);
		}

		private static Rect ConvertToRect(Vector2 size, PopupMouseAlignment mouseAlignment)
		{
			Vector2 mousePosition = GUIUtility.GUIToScreenPoint(Event.current.mousePosition);

			switch (mouseAlignment)
			{
				case PopupMouseAlignment.None:
				case PopupMouseAlignment.BottomRight:
					break;

				case PopupMouseAlignment.Right:
					mousePosition.y -= size.y / 2;
					break;
				case PopupMouseAlignment.Left:
					mousePosition.x -= size.x;
					break;
				case PopupMouseAlignment.Center:
					mousePosition.x -= size.x / 2;
					mousePosition.y -= size.y / 2;
					break;
				case PopupMouseAlignment.Top:
					mousePosition.x -= size.x / 2;
					mousePosition.y -= size.y;
					break;
				case PopupMouseAlignment.Bottom:
					mousePosition.x -= size.x / 2;
					break;
				case PopupMouseAlignment.TopLeft:
					mousePosition.x -= size.x;
					mousePosition.y -= size.y;
					break;
				case PopupMouseAlignment.BottomLeft:
					mousePosition.x -= size.x;
					break;
				case PopupMouseAlignment.TopRight:
					mousePosition.y -= size.y;
					break;

				default:
					throw new ArgumentOutOfRangeException(nameof(mouseAlignment), mouseAlignment, null);
			}

			return new Rect(mousePosition, size);
		}
#endregion

		/// <inheritdoc />
		public virtual void TryClose()
		{
			if (!isClosed)
			{
				isClosed = true;
				Close();
			}
		}

		private void CreateGUI()
		{
			// this is required to close the window in case it wasn't closed properly.
			if (Configuration is null)
			{
				try
				{
					Close();
				}
				catch
				{
					// ignored
				}
				return;
			}

			OnGUICreated();
			onPopupReady.Invoke(this);
		}

		/// <summary>
		/// Called right after the GUI of the popup was created.
		/// </summary>
		protected virtual void OnGUICreated() { }

		private void Update()
		{
			if (Configuration is null)
			{
				Close();
				return;
			}

			if (focusedPopup != null)
			{
				return;
			}

			if (focusLost)
			{
				CheckIfFocusRegained();
				return;
			}

			CheckIfFocusLost();
		}

		private void CheckIfFocusLost()
		{
			if (focusedWindow == this)
			{
				return;
			}

			switch (Configuration.AutoClose)
			{
				case AutoClose.Disabled:
					focusLost = true;
					break;
				case AutoClose.OnFocusLost:
					focusLost = true;
					OnFocusLost();
					break;
				case AutoClose.NonePopupFocused:
					focusLost = true;

					if (focusedWindow is IEditorPopup popup)
					{
						focusedPopup = popup;
						focusedPopup.OnClosed.Register(FocusedPopupClosed);
					}
					else
					{
						OnFocusLost();
					}
					break;
				default:
					throw new ArgumentOutOfRangeException();
			}
		}

		private void CheckIfFocusRegained()
		{
			if (focusedWindow == this)
			{
				focusLost = false;
				OnFocusRegained();
			}
		}

		private void FocusedPopupClosed()
		{
			focusedPopup.OnClosed.Unregister(FocusedPopupClosed);
			focusedPopup = null;
			Focus();
		}

		protected virtual void OnFocusLost()
		{
			TryClose();
		}

		protected virtual void OnFocusRegained() { }

		private void OnDestroy()
		{
			if (Configuration != null)
			{
				OnBeforeDestroyed();
				onClosed.Invoke();
			}
		}

		/// <summary>
		/// Called right before the popup will be destroyed.
		/// </summary>
		protected virtual void OnBeforeDestroyed() { }
	}
}
