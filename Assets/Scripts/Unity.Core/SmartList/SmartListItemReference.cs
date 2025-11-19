using System;
using Unity.Core.View;

namespace Unity.Core.SmartList
{
	[Serializable]
	public class SmartListItemReference : PrefabViewReference<ISmartListItem>
	{
		/// <inheritdoc />
		public SmartListItemReference(string guid) : base(guid) { }
	}
}
