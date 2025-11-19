using System;
using Core.Dependency;
using Core.ECS.Editor.Models;
using Core.Factory;
using Unity.Core.Editor.Windows;
using UnityEditor;
using UnityEngine;

namespace Core.ECS.Editor
{
	/// <summary>
	/// The unity <see cref="EditorWindow"/> of the <see cref="EcsEditor"/>.
	/// </summary>
	public abstract class EcsEditorWindow<TModel, TWindow> : BaseEditorWindow<TWindow>
		where TModel : IEcsEditorModel
		where TWindow : EcsEditorWindow<TModel, TWindow>
	{
		/// <inheritdoc />
		protected override string VisualTreeAssetPath => "Assets/Scripts/Core.ECS.Editor/UXML/EcsEditor.uxml";

		private EcsEditor instance;

		[Construct]
		private void Construct(IFactory factory, IEcsEditorModel model)
		{
			try
			{
				instance = new EcsEditor(factory, model, rootVisualElement);

				OnWindowOpened(instance);
			}
			catch (Exception e)
			{
				Debug.LogError($"Exception occurred when trying to open the {nameof(TWindow)}.");
				Debug.LogException(e);
			}
		}

		/// <inheritdoc />
		protected sealed override void OnDispose()
		{
			OnWindowClosed(instance);

			instance?.Dispose();
			instance = null;
		}

		/// <summary>
		/// Will be called right before the window as opened.
		/// </summary>
		protected virtual void OnWindowOpened(EcsEditor window) { }

		/// <summary>
		/// Will be called right after the window was closed.
		/// </summary>
		protected virtual void OnWindowClosed(EcsEditor window) { }
	}
}
