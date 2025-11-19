using System;

namespace Unity.Core.Editor.Test.TypeRenderer
{
	public interface IGenericDataEditorModel : IDisposable { }

	public class GenericDataEditorModel : IGenericDataEditorModel
	{
		/// <inheritdoc />
		public void Dispose() { }
	}
}
