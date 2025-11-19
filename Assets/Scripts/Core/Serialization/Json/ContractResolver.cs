using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Core.Serialization.Json
{
	/// <summary>
	/// Contract resolver used by <see cref="JsonSerializer"/>. <br/>
	/// It takes care of searching the <see cref="MemberInfo"/> to be serialized and applies some of the settings defined in the <see cref="JsonSerializerConfiguration"/>.
	/// </summary>
	internal class ContractResolver : DefaultContractResolver
	{
		private readonly JsonSerializerConfiguration configuration;

		public ContractResolver(JsonSerializerConfiguration configuration)
		{
			this.configuration = configuration;
		}

		protected override List<MemberInfo> GetSerializableMembers(Type objectType)
		{
			return SearchMembers(objectType);
		}

		private List<MemberInfo> SearchMembers(Type objectType)
		{
			var result = new List<MemberInfo>();

			SearchPublicMembers(objectType, result);
			if (configuration.SerializePrivate)
			{
				SearchPrivateMembers(objectType, result);
			}

			return result;
		}

		private void SearchPublicMembers(Type objectType, List<MemberInfo> list)
		{
			BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.Public;

			list.AddRange(
				objectType.GetMembers(bindingFlags)
				          .Where(MemberCanBeSerialized));
		}

		private void SearchPrivateMembers(Type objectType, List<MemberInfo> list)
		{
			BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.NonPublic;

			list.AddRange(objectType.GetMembers(bindingFlags)
			                        .Where(MemberCanBeSerialized));

			// GetMembers() does not search for private members of base classes, therefore they need to be searched recursively
			if (objectType.BaseType != null)
			{
				SearchPrivateMembers(objectType.BaseType, list);
			}
		}

		private bool MemberCanBeSerialized(MemberInfo memberInfo)
		{
			return memberInfo switch
			{
				PropertyInfo propertyInfo =>
					!TypeIsIgnored(propertyInfo.PropertyType)
					&& MemberTypeIsEnabled(MemberTypeSerialization.Properties),

				FieldInfo fieldInfo =>
					!TypeIsIgnored(fieldInfo.FieldType)
					&& MemberTypeIsEnabled(MemberTypeSerialization.Fields)
					&& FieldIsNotCompilerGenerated(fieldInfo),

				_ => false
			};
		}

		private bool TypeIsIgnored(Type type)
		{
			if (configuration.IgnoreTypes is null)
			{
				return false;
			}

			return configuration.IgnoreTypes.Contains(type);
		}

		private bool MemberTypeIsEnabled(MemberTypeSerialization memberType)
		{
			return configuration.MemberTypeSerialization.HasFlag(memberType);
		}

		private bool FieldIsNotCompilerGenerated(FieldInfo fieldInfo)
		{
			return !fieldInfo.IsDefined(typeof(CompilerGeneratedAttribute));
		}

		protected override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
		{
			var property = base.CreateProperty(member, MemberSerialization.Fields);
			return property;
		}
	}
}
