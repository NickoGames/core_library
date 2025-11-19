using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Core.Blueprints.Editor.Serialization;
using Core.Blueprints.Inheritance;
using Core.Serialization.Json;
using ILogger = Core.Logging.ILogger;

namespace Core.Blueprints.Editor
{
	/// <summary>
	/// <see cref="IEditorInheritanceBlueprintLoader"/> of the <see cref="BlueprintEditor{TEditorModel}"/>.
	/// </summary>
	public class EditorInheritanceBlueprintLoader : BaseInheritanceBlueprintLoader, IEditorInheritanceBlueprintLoader
	{
		private const string JsonFileExtension = ".json";

		private readonly DirectoryInfo blueprintDirectory;
		private readonly Dictionary<BlueprintId, FileInfo> fileInfosByBlueprintId = new();
		private EditorInheritanceBlueprintConverter inheritanceBlueprintConverter;

		/// <inheritdoc />
		public EditorInheritanceBlueprintLoader(
			InheritanceBlueprintLoaderSettings settings,
			JsonSerializer serializer,
			ILogger logger) : base(serializer, logger)
		{
			blueprintDirectory = settings.BlueprintDirectory;
			if (!serializer.TryGetConverter(out inheritanceBlueprintConverter))
			{
				throw new ArgumentException(
					$"The given {nameof(JsonSerializer)} has no {nameof(EditorInheritanceBlueprintConverter)}.");
			}
		}

#region Load
		/// <inheritdoc />
		public override IEnumerable<InheritanceBlueprintDefinition> LoadBlueprints()
		{
			return LoadBlueprintsAdvanced().Blueprints;
		}

		/// <inheritdoc />
		public IBlueprintLoadingResult LoadBlueprintsAdvanced()
		{
			fileInfosByBlueprintId.Clear();
			inheritanceBlueprintConverter.ClearMissingMemberInfo();

			List<InheritanceBlueprintDefinition> loadedBlueprints = new();
			foreach (FileInfo fileInfo in blueprintDirectory.GetFiles())
			{
				if (TryReadBlueprint(fileInfo, out string serializedBlueprint))
				{
					InheritanceBlueprintDefinition deserializedBlueprint = DeserializeBlueprint(serializedBlueprint);
					loadedBlueprints.Add(deserializedBlueprint);

					fileInfosByBlueprintId.Add(deserializedBlueprint.definition.id, fileInfo);
				}
			}

			IEnumerable<InvalidComponentInfo> invalidComponents = inheritanceBlueprintConverter.GetInvalidComponents();
			IEnumerable<MissingComponentInfo> missingComponents = inheritanceBlueprintConverter.GetMissingComponents();
			inheritanceBlueprintConverter.ClearMissingMemberInfo();

			return new BlueprintLoadingResult(loadedBlueprints, invalidComponents, missingComponents);
		}

		/// <inheritdoc />
		public IBlueprintLoadingResult ResolveBlueprints(
			IEnumerable<ComponentResolvingInfo> componentResolvingInfos,
			IEnumerable<FieldResolvingInfo> fieldResolvingInfos)
		{
			inheritanceBlueprintConverter.ClearResolvingInfo();
			inheritanceBlueprintConverter.AddComponentResolving(componentResolvingInfos);
			inheritanceBlueprintConverter.AddFieldResolving(fieldResolvingInfos);

			IBlueprintLoadingResult loadedBlueprints = LoadBlueprintsAdvanced();
			SaveBlueprints(loadedBlueprints.Blueprints);

			return loadedBlueprints;
		}

		private bool TryReadBlueprint(FileInfo fileInfo, out string serializedBlueprint)
		{
			if (fileInfo.Extension != JsonFileExtension)
			{
				serializedBlueprint = null;
				return false;
			}

			var streamReader = new StreamReader(fileInfo.OpenRead());
			serializedBlueprint = streamReader.ReadToEnd();
			streamReader.Close();
			return true;
		}
#endregion

#region Save
		/// <inheritdoc />
		public void SaveBlueprint(InheritanceBlueprintDefinition blueprint)
		{
			string serialized = Serializer.Serialize(blueprint);

			string blueprintName = CreateBlueprintName(blueprint);
			string blueprintPath = CreateBlueprintFilePath(blueprintName);

			RenameBlueprintFileIfNameChanged(blueprint.definition.id, blueprintPath);

			var streamWriter = new StreamWriter(blueprintPath);
			streamWriter.Write(serialized);
			streamWriter.Close();
		}

		/// <inheritdoc />
		public void SaveBlueprints(IEnumerable<InheritanceBlueprintDefinition> blueprints)
		{
			foreach (InheritanceBlueprintDefinition blueprint in blueprints)
			{
				SaveBlueprint(blueprint);
			}
		}

		/// <inheritdoc />
		public void DeleteBlueprint(InheritanceBlueprintDefinition blueprint)
		{
			string blueprintName = CreateBlueprintName(blueprint);
			string blueprintPath = CreateBlueprintFilePath(blueprintName);

			File.Delete(blueprintPath);
			fileInfosByBlueprintId.Remove(blueprint.definition.id);
		}

		private void RenameBlueprintFileIfNameChanged(BlueprintId blueprintId, string newFilePath)
		{
			if (fileInfosByBlueprintId.TryGetValue(blueprintId, out FileInfo currentFile))
			{
				string currentFilePath = currentFile.FullName;

				if (currentFilePath != newFilePath)
				{
					File.Move(currentFilePath, newFilePath);
					fileInfosByBlueprintId[blueprintId] = new FileInfo(newFilePath);
				}
			}
			else
			{
				fileInfosByBlueprintId.Add(blueprintId, new FileInfo(newFilePath));
			}
		}

		private string CreateBlueprintName(InheritanceBlueprintDefinition blueprint)
		{
			var nameBuilder = new StringBuilder(blueprint.definition.name);
			if (blueprint.definition.variantId != VariantId.Invalid)
			{
				nameBuilder.Append(" [");
				nameBuilder.Append(blueprint.definition.variantId.StringValue);
				nameBuilder.Append("]");
			}

			return nameBuilder.ToString();
		}

		private string CreateBlueprintFilePath(string fileName)
		{
			return $"{blueprintDirectory.FullName}/{fileName}.json";
		}
#endregion
	}
}
