using Unity.Core.Editor.Events;

namespace Unity.Core.Editor
{
	/// <summary>
	/// The context of a custom editor takes care of setting up the its DependencyInjection.
	/// </summary>
	/// <remarks>
	/// The <see cref="EditorRegistry"/> will take care of the <see cref="IEditorContext"/> instances and forward the custom editor instances to them.
	/// </remarks>
	public interface IEditorContext
	{
		/// <summary>
		/// The <see cref="IEditorEventHubCaller"/> of the context. 
		/// </summary>
		/// <remarks>
		/// The <see cref="EditorRegistry"/> will take care of forwarding the events to each added context.
		/// </remarks>
		IEditorEventHubCaller EventHubCaller { get; }

		/// <summary>
		/// Adds the <see cref="editor"/> instance to the context.
		/// </summary>
		void AddEditor<TEditor>(TEditor editor) where TEditor : class;
	}
}
