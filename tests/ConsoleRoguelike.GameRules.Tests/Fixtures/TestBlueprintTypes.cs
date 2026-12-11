namespace ConsoleRoguelike.GameRules.Tests.Fixtures;

/// <summary>
/// Types with the constructor shapes that blueprints create through reflection.
/// </summary>
public class BlueprintHumanoid : BaseHumanoid
{
    public BlueprintHumanoid(Guid id, string name) : base(id, name, 50, 50, null)
    {

    }
}

public class BlueprintCreature : TestCreature
{
    public Guid CreatedWithId { get; }

    public BlueprintCreature(Guid id) : base("Blueprint Creature")
    {
        CreatedWithId = id;
    }
}

public abstract class AbstractBlueprintItem : BaseItem
{
    protected AbstractBlueprintItem(Guid id, ItemCondition condition, ItemQuality quality) : base(id, ItemCategory.Misc, condition, quality, 1f, 10)
    {

    }
}

public class ConcreteBlueprintItem : AbstractBlueprintItem
{
    public ConcreteBlueprintItem(Guid id, ItemCondition condition, ItemQuality quality) : base(id, condition, quality)
    {

    }
}

public class OtherConcreteBlueprintItem : AbstractBlueprintItem
{
    public OtherConcreteBlueprintItem(Guid id, ItemCondition condition, ItemQuality quality) : base(id, condition, quality)
    {

    }
}
