using System;
using Core.Blueprints.Editor.Models;
using Core.Blueprints.Serialization;

namespace Core.Blueprints.Editor.Serialization
{
	/// <summary>
	/// Implementation of the <see cref="BlueprintIdConverter"/> which uses the <see cref="IBlueprintEditorModel"/> to provide the names of the blueprint.
	/// </summary>
	public class EditorBlueprintIdConverter : BlueprintIdConverter
	{
		private readonly Func<IBlueprintCatalogModel> modelFactory;

		private IBlueprintCatalogModel Model
		{
			get { return model ??= modelFactory.Invoke(); }
		}
		private IBlueprintCatalogModel model;

		// TODO: find a better solution than a model factory
		public EditorBlueprintIdConverter(Func<IBlueprintCatalogModel> modelFactory)
		{
			this.modelFactory = modelFactory;
		}

		/// <inheritdoc />
		protected override string GetBlueprintName(BlueprintId id)
		{
			if (Model != null && Model.TryGetBlueprint(id, out IBlueprintModel blueprintModel))
			{
				return blueprintModel.Name;
			}
			return base.GetBlueprintName(id);
		}
	}
}
