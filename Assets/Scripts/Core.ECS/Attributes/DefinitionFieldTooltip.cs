using System;
using Core.ECS.States;

namespace Core.ECS.Attributes
{
	/// <summary>
	/// Description of a field in a <see cref="IComponentState"/>.
	/// </summary>
	public class StateFieldTooltip : Attribute
	{
		public string Tooltip { get; }

		public StateFieldTooltip(string tooltip)
		{
			Tooltip = tooltip;
		}
	}
}
