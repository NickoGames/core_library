using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Core.Serialization.Json
{
    /// <summary>
    /// Configuration for the <see cref="JsonSerializer"/>.
    /// </summary>
    public class JsonSerializerConfiguration
    {
	    private MemberTypeSerialization? memberTypeSerialization;
	    private HashSet<Type> ignoreTypes;
	    private IList<JsonConverter> converter;
	    private bool? serializePrivate;

	    /// <summary>
	    /// Default value is fields.
	    /// </summary>
	    public MemberTypeSerialization MemberTypeSerialization
	    {
		    get => memberTypeSerialization ?? MemberTypeSerialization.Fields;
		    set => memberTypeSerialization = value;
	    }

	    /// <summary>
	    /// Types that will be ignored.
	    /// </summary>
	    public HashSet<Type> IgnoreTypes
	    {
		    get => ignoreTypes ?? new HashSet<Type>();
		    set => ignoreTypes = value;
	    }

	    /// <summary>
	    /// Converters to use.
	    /// </summary>
	    public IList<JsonConverter> Converters
	    {
		    get => converter ?? new List<JsonConverter>();
		    set => converter = value;
	    }

	    /// <summary>
	    /// Should private member be serialized as well?
	    /// </summary>
	    public bool SerializePrivate
	    {
		    get => serializePrivate ?? false;
		    set => serializePrivate = value;
	    }
    }
}
