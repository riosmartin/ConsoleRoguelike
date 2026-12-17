using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Items.Blueprints;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Items.Blueprints;

/// <summary>
/// Builds a copy of every type of a pool for each player, for what each one can want and never comes back, like recipes.
/// </summary>
public class CopyForEachPlayerExecutor : BlueprintExecutor
{
    private readonly PoolItemBlueprint _blueprint;

    public CopyForEachPlayerExecutor(PoolItemBlueprint blueprint) : base(blueprint, 100)
    {
        _blueprint = blueprint;
    }

    public override List<Item> Execute(World world)
    {
        List<Item> items = new List<Item>();
        foreach (Type itemType in _blueprint.Pool.GetTypes(world.Properties.ItemTypes))
        {
            GenericItemBlueprint copyBlueprint = new GenericItemBlueprint(itemType,
                                                                          _blueprint.MinCondition,
                                                                          _blueprint.MaxCondition,
                                                                          _blueprint.MinQuality,
                                                                          _blueprint.MaxQuality,
                                                                          null);
            for (int i = 0; i < world.Players.Count; i++)
            {
                items.Add(copyBlueprint.Build(world));
            }
        }

        return items;
    }
}
