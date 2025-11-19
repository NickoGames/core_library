using System;

namespace Core.Serialization
{
	/// <summary>
	/// Types of member that will be serialized.
	/// </summary>
	[Flags]
	public enum MemberTypeSerialization
	{
		Fields = 1 << 0,
		Properties = 1 << 1,
	}
}
