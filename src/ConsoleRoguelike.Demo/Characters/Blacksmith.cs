using ConsoleRoguelike.Demo.Characters.AI;
using ConsoleRoguelike.Demo.Characters.Conversations.Blacksmith;
using ConsoleRoguelike.GameRules.Characters.Factions;

namespace ConsoleRoguelike.Demo.Characters;

/// <summary>
/// Never leaves its place, but hits back whoever attacks it.
/// </summary>
public class Blacksmith : BaseNpc
{
    public Blacksmith(Guid id, string name) : base(id, name, 100, 50, new BlacksmithConversation(), CreateAI())
    {
        AddFaction(CharacterFaction.Citizen);
    }

    private static CharacterAI CreateAI()
    {
        return new CharacterAI(new AttackBehavior(new CharacterDetector(), false));
    }
}
