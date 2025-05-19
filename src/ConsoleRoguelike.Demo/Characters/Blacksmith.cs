using ConsoleRoguelike.Demo.Characters.Conversations.Blacksmith;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Characters;

public class Blacksmith : BaseHumanoid
{
    public Blacksmith(Guid id, string name) : base(id, name, 100, 50, new BlacksmithConversation())
    {

    }

    public override CharacterAction GetAction(World world)
    {
        return new PassAction();
    }
}