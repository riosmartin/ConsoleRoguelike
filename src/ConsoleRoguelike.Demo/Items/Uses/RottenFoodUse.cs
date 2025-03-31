using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Demo.Items.Uses;

public class RottenFoodUse : ConsumableUseOnSelf
{
    public RottenFoodUse() : base(1, new Dictionary<CharacterResource, int>() { { CharacterResource.Hp, -5 } })
    {

    }
}