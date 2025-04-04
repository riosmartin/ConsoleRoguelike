using ConsoleRoguelike.Demo.Skills.Abilities.RedMagic;

namespace ConsoleRoguelike.Demo.Items.Instances
{
    public class SparkWand : BaseMagicWand
    {
        public SparkWand(int currentCondition, int quality) : base(currentCondition, quality, 150, new SparkAbility())
        {

        }
    }
}