using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json;

namespace Core.Serialization.Json
{
	/// <summary>
	/// <see cref="ISerializer"/> for Json.
	/// </summary>
	/// <remarks>
	/// The serializer is using Newtonsoft.Json. <br/>
	/// <see cref="JsonConverter"/> for types of the Core assembly are included  by default.
	/// </remarks>
	public class JsonSerializer : ISerializer
	{
		protected JsonSerializerSettings SerializerSettings { get; }
		private readonly Dictionary<Type, JsonConverter> convertByType = new();

		/// <summary>
		/// Will use the default <see cref="JsonSerializerConfiguration"/>.
		/// </summary>
		public JsonSerializer()
		{
			SerializerSettings = CreateDefaultSettings(new JsonSerializerConfiguration());
			LoadConverterByType(SerializerSettings.Converters);
		}

		/// <summary>
		/// Will use the provided <see cref="JsonSerializerConfiguration"/>.
		/// </summary>
		public JsonSerializer(JsonSerializerConfiguration configuration)
		{
			SerializerSettings = CreateDefaultSettings(configuration);
			LoadConverterByType(SerializerSettings.Converters);
		}

		/// <summary>
		/// Will use the default <see cref="JsonSerializerConfiguration"/> and the provided <see cref="JsonConverter"/>.
		/// </summary>
		/// <param name="converter">Converter to use.</param>
		public JsonSerializer(IEnumerable<JsonConverter> converter)
		{
			var configuration = new JsonSerializerConfiguration
			{
				Converters = new List<JsonConverter>(converter)
			};

			SerializerSettings = CreateDefaultSettings(configuration);
			LoadConverterByType(SerializerSettings.Converters);
		}

		/// <summary>
		/// Will use the default <see cref="JsonSerializerConfiguration"/> and the <see cref="JsonConverter"/> of the provided <see cref="Assembly"/>.
		/// </summary>
		/// <param name="converterAssemblies">Assemblies containing the <see cref="JsonConverter"/>.</param>
		/// <remarks>
		/// The instances of the <see cref="JsonConverter"/>s will be created automatically.<br/>
		/// Only <see cref="JsonConverter"/> with a parameterless constructor can be created.
		/// </remarks>
		public JsonSerializer(IEnumerable<Assembly> converterAssemblies) : this(converterAssemblies, Enumerable.Empty<JsonConverter>())
		{
		}

		/// <summary>
		/// Will use the default <see cref="JsonSerializerConfiguration"/> and the provided <see cref="JsonConverter"/> as well as the converter in the provided <see cref="Assembly"/>.
		/// </summary>
		/// <param name="converterAssemblies">Assemblies containing <see cref="JsonConverter"/>.</param>
		/// <param name="additionalConverter">Additional Converter to use.</param>
		/// <remarks>
		/// The instances of the <see cref="JsonConverter"/>s from the <see cref="Assembly"/> will be created automatically.<br/>
		/// Only <see cref="JsonConverter"/> with a parameterless constructor can be created.<br/>
		/// Duplicated converter from the <see cref="converterAssemblies"/> will be ignored.<br/>
		/// You should only use this constructor if you need to provide additional <see cref="JsonConverter"/> without a parameterless constructor.
		/// </remarks>
		public JsonSerializer(IEnumerable<Assembly> converterAssemblies, IEnumerable<JsonConverter> additionalConverter)
		{
			var configuration = new JsonSerializerConfiguration
			{
				Converters = new List<JsonConverter>()
			};

			var converterTypes = new HashSet<Type>();
			foreach (JsonConverter currentConverter in additionalConverter)
			{
				configuration.Converters.Add(currentConverter);
				converterTypes.Add(currentConverter.GetType());
			}

			foreach (Assembly assembly in converterAssemblies)
			{
				foreach (Type type in assembly.GetTypes())
				{
					if (type.IsAbstract || type.IsInterface)
					{
						continue;
					}

					if (type.IsSubclassOf(typeof(JsonConverter)))
					{
						if (converterTypes.Contains(type))
						{
							continue;
						}

						try
						{
							var converterInstance = (JsonConverter)Activator.CreateInstance(type);
							configuration.Converters.Add(converterInstance);
							converterTypes.Add(type);
						}
						catch
						{
							// ignored
						}
					}
				}
			}

			SerializerSettings = CreateDefaultSettings(configuration);
			LoadConverterByType(SerializerSettings.Converters);
		}

		/// <summary>
		/// Use the provided <see cref="JsonSerializerSettings"/>.
		/// </summary>
		/// <param name="settings">Settings to use.</param>
		/// <remarks>
		/// <see cref="JsonConverter"/> for types of the Core assembly are still included  by default.
		/// </remarks>
		public JsonSerializer(JsonSerializerSettings settings)
		{
			SerializerSettings = settings;
			AddDefaultConverter(settings.Converters);
			LoadConverterByType(SerializerSettings.Converters);
		}

		private JsonSerializerSettings CreateDefaultSettings(JsonSerializerConfiguration configuration)
		{
			var settings = new JsonSerializerSettings
			{
				ContractResolver = new ContractResolver(configuration),
				Converters = new List<JsonConverter>(configuration.Converters),
				DefaultValueHandling = DefaultValueHandling.Ignore,
				NullValueHandling = NullValueHandling.Ignore,
				TypeNameHandling = TypeNameHandling.Auto,
				Formatting = Formatting.Indented
			};

			AddDefaultConverter(settings.Converters);

			return settings;
		}

		private void LoadConverterByType(IEnumerable<JsonConverter> converters)
		{
			foreach (JsonConverter jsonConverter in converters)
			{
				if (!convertByType.ContainsKey(jsonConverter.GetType()))
				{
					convertByType.Add(jsonConverter.GetType(), jsonConverter);
				}
			}
		}

		private static void AddDefaultConverter(IList<JsonConverter> converters)
		{
			// the default converter for Core can be added here.
		}

		/// <inheritdoc />
		public virtual string Serialize(object value)
		{
			return JsonConvert.SerializeObject(value, SerializerSettings);
		}

		/// <inheritdoc />
		public virtual T Deserialize<T>(string value)
		{
			return JsonConvert.DeserializeObject<T>(value, SerializerSettings);
		}

		/// <inheritdoc />
		public virtual object Deserialize(string value, Type type)
		{
			return JsonConvert.DeserializeObject(value, type);
		}

		/// <inheritdoc />
		public virtual void Populate(string value, object target)
		{
			JsonConvert.PopulateObject(value, target, SerializerSettings);
		}

		/// <summary>
		/// Tries to get the converter of the given type that is used by the serializer.
		/// </summary>
		/// <typeparam name="TConverter">The type of the converter.</typeparam>
		/// <param name="converter">The convert instance in case one was found.</param>
		/// <returns>True in case the converter was found.</returns>
		public bool TryGetConverter<TConverter>(out TConverter converter)
			where TConverter : JsonConverter
		{
			if (convertByType.TryGetValue(typeof(TConverter), out JsonConverter availableConverter))
			{
				converter = (TConverter)availableConverter;
				return true;
			}

			converter = null;
			return false;
		}
	}
}
