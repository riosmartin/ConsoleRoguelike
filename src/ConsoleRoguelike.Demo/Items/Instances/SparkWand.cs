using ConsoleRoguelike.Demo.Skills.Abilities.RedMagic;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class SparkWand : BaseMagicWand
{
    public SparkWand(ItemCondition condition, ItemQuality quality) : base(condition, quality, 150, new SparkAbility())
    {

    }
}