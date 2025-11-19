using System;

namespace Core.Blueprints.Attributes
{
	/// <summary>
	/// Description of a field in a <see cref="IComponentDefinition"/>.
	/// </summary>
	public class DefinitionFieldTooltip : Attribute
	{
		public string Tooltip { get; }

		public DefinitionFieldTooltip(string tooltip)
		{
			Tooltip = tooltip;
		}
	}
}
