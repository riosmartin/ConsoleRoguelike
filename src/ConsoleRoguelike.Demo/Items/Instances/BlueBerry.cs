using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class BlueBerry : BaseBerry
{
    public BlueBerry(int currentCondition, int quality) : base(currentCondition, quality, CharacterResource.BlueMana)
    {

    }
}