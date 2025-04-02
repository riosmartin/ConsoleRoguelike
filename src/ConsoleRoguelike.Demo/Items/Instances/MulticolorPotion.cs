using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class MulticolorPotion : BaseManaPotion
{
    private static readonly List<CharacterResource> _manaTypes = new List<CharacterResource> {
        CharacterResource.BlackMana,
        CharacterResource.BlueMana,
        CharacterResource.RedMana,
        CharacterResource.GreenMana
    };
    public MulticolorPotion(int currentCondition, int quality) : base(currentCondition, quality, _manaTypes)
    {

    }
}