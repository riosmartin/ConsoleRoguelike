using ConsoleRoguelike.Demo.Characters.AI;
using ConsoleRoguelike.GameRules.Characters.Factions;

namespace ConsoleRoguelike.Demo.Characters;

/// <summary>
/// Stays where it is, and runs away from whoever attacks it.
/// </summary>
public class Citizen : BaseNpc
{
    public Citizen(Guid id, string name) : base(id, name, 100, 50, null, CreateAI())
    {
        AddFaction(CharacterFaction.Citizen);
    }

    private static CharacterAI CreateAI()
    {
        return new CharacterAI(new FleeBehavior(new CharacterDetector()));
    }
}
