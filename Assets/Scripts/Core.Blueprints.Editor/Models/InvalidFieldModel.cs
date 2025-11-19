using System;
using System.Collections.Generic;
using System.Reflection;
using Core.Blueprints.Editor.Serialization;

namespace Core.Blueprints.Editor.Models
{
	/// <inheritdoc cref="IInvalidFieldModel"/>>
	public class InvalidFieldModel : IInvalidFieldModel, IDisposable
	{
		/// <inheritdoc />
		public string Name => invalidFieldInfo.Name;

		/// <inheritdoc />
		public Type ComponentType => invalidFieldInfo.ComponentType;

		/// <inheritdoc />
		public FieldResolvingMethod ResolvingMethod { get; set; } = FieldResolvingMethod.Delete;

		/// <inheritdoc />
		public IEnumerable<FieldInfo> AvailableFields => availableFields;

		/// <inheritdoc />
		public FieldInfo ResolvedField { get; set; }

		private readonly InvalidFieldInfo invalidFieldInfo;
		private readonly List<FieldInfo> availableFields = new();

		public InvalidFieldModel(InvalidFieldInfo invalidFieldInfo)
		{
			this.invalidFieldInfo = invalidFieldInfo;

			foreach (FieldInfo fieldInfo in invalidFieldInfo.ComponentType.GetFields())
			{
				availableFields.Add(fieldInfo);
			}
		}

		/// <inheritdoc />
		public void Dispose() { }
	}
}
