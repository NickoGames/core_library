using System;
using System.Collections.Generic;
using Core.Blueprints.Editor.Serialization;
using Core.Disposing;

namespace Core.Blueprints.Editor.Models
{
	/// <inheritdoc cref="IInvalidComponentModel"/>>
	public class InvalidComponentModel : IInvalidComponentModel, IDisposable
	{
		/// <inheritdoc />
		public Type Type => invalidComponentInfo.Type;

		/// <inheritdoc />
		public IEnumerable<IInvalidFieldModel> InvalidFields => fields;

		private readonly InvalidComponentInfo invalidComponentInfo;
		private readonly ComponentDefinitionSource[] componentDefinitionSource;
		private readonly DisposableList<InvalidFieldModel> fields = new();

		public InvalidComponentModel(
			InvalidComponentInfo invalidComponentInfo,
			ComponentDefinitionSource[] componentDefinitionSource)
		{
			this.invalidComponentInfo = invalidComponentInfo;
			this.componentDefinitionSource = componentDefinitionSource;

			CreateFields();
		}

		/// <inheritdoc />
		public void Dispose()
		{
			fields.Dispose();
		}

		private void CreateFields()
		{
			foreach (InvalidFieldInfo invalidFieldInfo in invalidComponentInfo.Fields)
			{
				var model = new InvalidFieldModel(invalidFieldInfo);
				fields.Add(model);
			}
		}
	}
}
