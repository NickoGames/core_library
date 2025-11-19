using Core.Blueprints;

namespace Core.ECS
{
    public interface IBlueprintAccessor
    {
	    public BlueprintId GetBlueprintId(EntityId entityId);

	    public IBlueprint GetBlueprint(EntityId entityId);

	    public IBlueprint GetBlueprint(BlueprintId blueprintId);
    }
}
