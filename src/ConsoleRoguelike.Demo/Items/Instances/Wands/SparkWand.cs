using ConsoleRoguelike.Demo.Skills.Abilities.RedMagic;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Wands;

public class SparkWand : BaseMagicWand
{
    public SparkWand(Guid id,
                     ItemCondition condition,
                     ItemQuality quality) : base(id, condition, quality, 150, new SparkAbility())
    {

    }
}