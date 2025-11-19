using Core.Events;

namespace Unity.Core.Editor.ClassRendering.TypeRenderer
{
	/// <summary>
	/// A <see cref="ITypeRenderer"/> that is foldable.<br/>
	/// This is required e.g. for the <see cref="FieldRenderer"/> to set the folding of the field.
	/// </summary>
	public interface IFoldableRenderer
	{
		IEvent<bool> OnFoldingCached { get; }

		bool IsFolded { get; }

		void SetFolding(bool unfolded);
	}
}
