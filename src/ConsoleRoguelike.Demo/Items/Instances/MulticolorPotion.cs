using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class MulticolorPotion : BaseManaPotion
{
    private static readonly List<CharacterResource> _manaTypes = new List<CharacterResource> {
        CharacterResource.BlackMana,
        CharacterResource.BlueMana,
        CharacterResource.RedMana,
        CharacterResource.GreenMana
    };
    public MulticolorPotion(ItemCondition condition, ItemQuality quality) : base(condition, quality, _manaTypes)
    {

    }
}