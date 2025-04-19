using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Potions;

public class MulticolorPotion : BaseManaPotion
{
    private static readonly List<CharacterResource> _manaTypes = new List<CharacterResource> {
        CharacterResource.BlackMana,
        CharacterResource.BlueMana,
        CharacterResource.RedMana,
        CharacterResource.GreenMana
    };
    public MulticolorPotion(Guid id,
                            ItemCondition condition,
                            ItemQuality quality) : base(id, condition, quality, _manaTypes)
    {

    }
}