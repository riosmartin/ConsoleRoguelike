using ConsoleRoguelike.Demo.Characters.AI;
using ConsoleRoguelike.Demo.Characters.Conversations.Guard;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Factions;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Characters;

/// <summary>
/// Roams attacking any criminal it sees, and defends the citizens: it is also hostile to the factions that the citizens are hostile to,
/// and hunts the players among them. What it does in peace is the only difference between the kinds of guards.
/// </summary>
public class Guard : BaseNpc
{
    public Guard(Guid id, string name) : this(id, name, new RoamBehavior(new Random(), avoidsTransitions: true))
    {

    }

    protected Guard(Guid id, string name, AIBehavior peacefulBehavior) : base(id, name, 120, 80, new GuardConversation(), CreateAI(peacefulBehavior))
    {
        AddFaction(CharacterFaction.Citizen);
        AddEnemyFaction(CharacterFaction.Criminal);
    }

    public override bool IsHostileTo(Character character, World world)
    {
        return base.IsHostileTo(character, world) || character.Factions.Any(x => world.IsFactionHostileTo(CharacterFaction.Citizen, x));
    }

    private static CharacterAI CreateAI(AIBehavior peacefulBehavior)
    {
        CharacterDetector targetDetector = new CharacterDetector();
        return new CharacterAI(new AttackBehavior(targetDetector, avoidsTransitions: true), new HuntBehavior(), peacefulBehavior);
    }
}
