using System;

namespace Core.Serialization
{
	/// <summary>
	/// Serialize for serializing and deserializing <see cref="object"/>.
	/// </summary>
	public interface ISerializer
	{
		/// <summary>
		/// Serializes the object.
		/// </summary>
		/// <param name="value">Object to serialize.</param>
		/// <returns>The serializes object.</returns>
		string Serialize(object value);

		/// <summary>
		/// Deserializes the object.
		/// </summary>
		/// <typeparam name="T">Type of the object.</typeparam>
		/// <param name="value">The serializes object.</param>
		/// <returns>The deserialized object</returns>
		T Deserialize<T>(string value);

		/// <summary>
		/// Deserializes the object with a defined type.
		/// </summary>
		/// <param name="type">Type of the object.</param>
		/// <param name="value">The serializes object.</param>
		/// <returns>The deserialized object</returns>
		object Deserialize(string value, Type type);

		/// <summary>
		/// Populates the serialized object on an existing object.
		/// </summary>
		/// <param name="value">The serializes object.</param>
		/// <param name="target">The existing object.</param>
		void Populate(string value, object target);
	}
}
