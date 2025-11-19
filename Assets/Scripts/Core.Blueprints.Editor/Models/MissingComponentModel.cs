using System;
using System.Collections.Generic;
using System.Linq;
using Core.Blueprints.Editor.Serialization;
using Core.Disposing;
using Core.Events;

namespace Core.Blueprints.Editor.Models
{
	/// <inheritdoc cref="IMissingComponentModel"/>>
	public class MissingComponentModel : IMissingComponentModel, IDisposable
	{
		/// <inheritdoc />
		public IEvent<IEnumerable<IInvalidFieldModel>> OnInvalidFieldsChanged => onInvalidFieldsChanged;
		private readonly MultiRegisterEvent<IEnumerable<IInvalidFieldModel>> onInvalidFieldsChanged = new();

		/// <inheritdoc />
		public string Name => missingComponentInfo.Name;

		/// <inheritdoc />
		public ComponentResolvingMethod ResolvingMethod { get; set; } = ComponentResolvingMethod.Delete;

		/// <inheritdoc />
		public IEnumerable<Type> AvailableTypes => availableTypes;

		/// <inheritdoc />
		public Type ResolvedType
		{
			get => resolvedType;
			set
			{
				resolvedType = value;

				RefreshFields();
				onInvalidFieldsChanged.Invoke(fields);
			}
		}
		private Type resolvedType;

		/// <inheritdoc />
		public IEnumerable<IInvalidFieldModel> InvalidFields => fields;

		private readonly MissingComponentInfo missingComponentInfo;
		private readonly DisposableList<InvalidFieldModel> fields = new();
		private readonly List<Type> availableTypes = new();

		public MissingComponentModel(
			MissingComponentInfo missingComponentInfo,
			ComponentDefinitionSource[] componentDefinitionSources)
		{
			this.missingComponentInfo = missingComponentInfo;

			foreach (ComponentDefinitionSource componentDefinitionSource in componentDefinitionSources)
			{
				foreach (Type componentDefinitionType in componentDefinitionSource.GetComponentDefinitionTypes())
				{
					availableTypes.Add(componentDefinitionType);
				}
			}
		}

		/// <inheritdoc />
		public void Dispose()
		{
			fields.Dispose();
		}

		private void RefreshFields()
		{
			fields.Dispose();
			if (ResolvedType is null)
			{
				return;
			}

			var resolveTypeFields = new HashSet<string>(ResolvedType.GetFields().Select(x => x.Name));
			foreach (string fieldName in missingComponentInfo.Fields)
			{
				if (!resolveTypeFields.Contains(fieldName))
				{
					var model = new InvalidFieldModel(new InvalidFieldInfo(ResolvedType, fieldName));
					fields.Add(model);
				}
			}
		}
	}
}
