namespace Core.Blueprints
{
	public static class BlueprintExtensions
	{
		public static bool IsChildOf(this IBlueprint child, IBlueprint parent)
		{
			IBlueprint currentParent = child.Parent;
			
			while (currentParent != null)
			{
				if (currentParent == parent)
				{
					return true;
				}

				currentParent = currentParent.Parent;
			}

			return false;
		}

		public static bool IsParentOf(this IBlueprint parent, IBlueprint child)
		{
			return child.IsChildOf(parent);
		}
	}
}
